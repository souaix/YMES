using Npgsql;

namespace YMes.Api.Wip;

internal static class Wp507ProviderGuard
{
    // Point-in-time drift check. Administrative DDL must still be coordinated with the provider.
    internal static async Task<bool> IsReadyAsync(NpgsqlConnection c, NpgsqlTransaction t, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand("""
            WITH ids AS (
              SELECT to_regclass('"YMES".ym_wp507_release_request') AS r,
                     to_regclass('"YMES".tblwipfuturewait') AS w,
                     to_regclass('"YMES".tblsyseventlog') AS e,
                     to_regprocedure('"YMES".ym_wp507_release(uuid,text,text,text,integer,text,text)') AS f,
                     to_regprocedure('"YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text)') AS q,
                     (SELECT oid FROM pg_roles WHERE rolname='postgres') AS owner_oid
            )
            SELECT COALESCE(
              r IS NOT NULL AND w IS NOT NULL AND e IS NOT NULL AND f IS NOT NULL AND q IS NOT NULL AND owner_oid IS NOT NULL
              AND (SELECT count(*) FROM pg_class WHERE oid IN(r,w,e) AND relkind='r' AND relowner=owner_oid AND NOT relrowsecurity AND NOT relforcerowsecurity)=3
              AND obj_description(r,'pg_class')='YMES WP507 release idempotency receipts; migration 0141'
              AND (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped)=7
              AND NOT EXISTS(SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
              AND NOT EXISTS(SELECT 1 FROM pg_attrdef WHERE adrelid=r)
              AND (SELECT count(*) FROM pg_constraint WHERE conrelid=r)=3
              AND (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p')='PRIMARY KEY (requestid)'
              AND (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_ym_wp507_waittime' AND contype='c')='CHECK ((waittime = ANY (ARRAY[(0)::numeric, (1)::numeric])))'
              AND (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_ym_wp507_version' AND contype='c')='CHECK (((length(rowversion) >= 1) AND (length(rowversion) <= 2048)))'
              AND NOT EXISTS(SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
              AND (SELECT count(*) FROM pg_index WHERE indrelid=r)=1
              AND EXISTS(SELECT 1 FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND x.relname='pk_ym_wp507_release_request')
              AND (SELECT count(*) FROM pg_attribute WHERE attrelid=w AND attnum>0 AND NOT attisdropped)=7
              AND (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=w AND contype='p')='PRIMARY KEY (lotno, opno, waittime)'
              AND (SELECT count(*) FROM pg_attribute WHERE attrelid=e AND attnum>0 AND NOT attisdropped)=7
              AND NOT EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid IN(r,w,e) AND NOT tgisinternal)
              AND NOT EXISTS(SELECT 1 FROM pg_constraint WHERE contype='f' AND (conrelid IN(r,w,e) OR confrelid IN(r,w,e)))
              AND NOT EXISTS(SELECT 1 FROM pg_rewrite WHERE ev_class IN(r,w,e) AND rulename<>'_RETURN')
              AND NOT EXISTS(
                SELECT 1 FROM (VALUES
                  (r,'requestid','uuid',true),(r,'actor','character varying(10)',true),(r,'lotno','character varying(50)',true),(r,'opno','character varying(20)',true),
                  (r,'waittime','numeric(1,0)',true),(r,'rowversion','text',true),(r,'releasedat','timestamp(0) without time zone',true),
                  (w,'lotno','character varying(50)',true),(w,'opno','character varying(20)',true),(w,'waittime','numeric(1,0)',true),
                  (w,'description','character varying(3000)',false),(w,'creator','character varying(10)',false),(w,'createdate','timestamp without time zone',false),(w,'lotserial','character varying(55)',false),
                  (e,'userid','character varying(10)',true),(e,'recorddate','timestamp(0) without time zone',true),(e,'servicename','character varying(30)',true),
                  (e,'description','text',false),(e,'keyfield','character varying(1000)',false),(e,'keyvalue','character varying(1000)',false),(e,'computername','character varying(50)',false)
                ) AS v(rel,col,typ,nn)
                LEFT JOIN pg_attribute a ON a.attrelid=v.rel AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped
                WHERE a.attname IS NULL OR a.attnotnull<>v.nn OR a.attgenerated<>'' OR format_type(a.atttypid,a.atttypmod)<>v.typ)
              AND (SELECT count(*) FROM pg_proc WHERE oid IN(f,q) AND prokind='f' AND prosecdef AND proowner=owner_oid
                   AND proconfig=ARRAY['search_path=pg_catalog, pg_temp'] AND provolatile='v' AND proparallel='u' AND NOT proleakproof AND NOT proisstrict AND NOT proretset AND pronargdefaults=0 AND prorettype='int4'::regtype)=2
              AND (SELECT md5(replace(prosrc,chr(13),'')) FROM pg_proc WHERE oid=f)='b980c83708c04216be42be4b36620d64'
              AND (SELECT md5(replace(prosrc,chr(13),'')) FROM pg_proc WHERE oid=q)='7e8baefb0d6fbfdbf810b2210662c2f4'
              AND has_function_privilege(current_user,f,'EXECUTE') AND has_function_privilege(current_user,q,'EXECUTE')
              AND NOT EXISTS(SELECT 1 FROM pg_proc p CROSS JOIN LATERAL aclexplode(coalesce(p.proacl,acldefault('f',p.proowner))) a
                   WHERE p.oid IN(f,q) AND a.grantee NOT IN(owner_oid,(SELECT oid FROM pg_roles WHERE rolname=current_user),COALESCE((SELECT oid FROM pg_roles WHERE rolname='ymes_app'),0::oid)))
              AND NOT EXISTS(SELECT 1 FROM pg_class c CROSS JOIN LATERAL aclexplode(coalesce(c.relacl,acldefault('r',c.relowner))) a WHERE c.oid=r AND a.grantee<>owner_oid)
              AND has_table_privilege(current_user,w,'SELECT')
              AND NOT has_table_privilege(current_user,w,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
              AND NOT EXISTS(SELECT 1 FROM pg_attribute a WHERE a.attrelid=w AND a.attnum>0 AND NOT a.attisdropped AND has_column_privilege(current_user,w,a.attname,'INSERT,UPDATE,REFERENCES'))
              AND NOT has_table_privilege(current_user,r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER'),false)
            FROM ids;
            """, c, t);
        return (bool)(await cmd.ExecuteScalarAsync(ct) ?? false);
    }
}
