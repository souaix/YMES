-- MANUAL ONLY: 0172 rollback; requires separate review, verified backup and no external consumers.
BEGIN;
SET LOCAL statement_timeout='15s';
SET LOCAL search_path=pg_catalog,pg_temp;
DO $target$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0172 wrong database, cluster, user, encoding, version or schema';
 END IF;
END $target$;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:QC105-REASON-SUBTYPE:0172',0));
LOCK TABLE "YMES".tblqcreasonsubtypebasis IN ACCESS EXCLUSIVE MODE;
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblqcreasonsubtypebasis'); names text[]; types text[]; required boolean[];
BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0172 postcheck target mismatch';
 END IF;
 IF (SELECT count(*) FROM pg_class WHERE replace(lower(relname),'_','')='tblqcreasonsubtypebasis')<>1
    OR EXISTS (SELECT FROM pg_type t WHERE replace(lower(t.typname),'_','')='tblqcreasonsubtypebasis'
       AND NOT EXISTS (SELECT FROM pg_class c JOIN pg_namespace n ON n.oid=c.relnamespace JOIN pg_type rt ON rt.oid=c.reltype
       WHERE n.nspname='YMES' AND c.relname='tblqcreasonsubtypebasis'
       AND (t.oid=rt.oid OR (t.typtype='b' AND t.typelem=rt.oid AND rt.typarray=t.oid)))) THEN
  RAISE EXCEPTION '0172 postcheck missing table or alias collision';
 END IF;
 IF r IS NULL THEN RAISE EXCEPTION '0172 table missing'; END IF;
 IF (SELECT count(*) FROM pg_class WHERE replace(lower(relname),'_','')='pktblqcreasonsubtypebasis')<>1
    OR NOT EXISTS (SELECT FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid
       JOIN pg_namespace n ON n.oid=x.relnamespace
       WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready
         AND n.nspname='YMES' AND x.relname='pk_tblqcreasonsubtypebasis')
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','')='pktblqcreasonsubtypebasis') THEN
  RAISE EXCEPTION '0172 primary index missing, invalid or alias collision';
 END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['reasontype','reasonsubtype','reasonsubtypename','description','creator','createdate','issuestate','datastamp','reviser','revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['numeric(1,0)','character varying(50)','character varying(100)','character varying(255)','character varying(10)','timestamp without time zone','numeric(1,0)','numeric(11,0)','character varying(10)','timestamp without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[false,true,false,false,false,false,true,false,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>2
    OR (SELECT count(*) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname=ANY(ARRAY['issuestate','datastamp']) AND pg_get_expr(d.adbin,d.adrelid)='0')<>2
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'YMES QC105 migration 0172 source MESTEST.TBLQCREASONSUBTYPEBASIS'
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (reasonsubtype)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0172 table structure, ownership or privileges differ';
 END IF;
 IF EXISTS (SELECT FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
    OR EXISTS (SELECT FROM "YMES".tblqcreasonsubtypebasis LIMIT 1) THEN
  RAISE EXCEPTION '0172 inheritance or nonempty table';
 END IF;
 -- DROP RESTRICT may still automatically remove AUTO/INTERNAL dependents.
 -- Permit only this table's expected rowtype, PK and two verified defaults.
 IF (SELECT relhasrules FROM pg_class WHERE oid=r)
    OR ((SELECT reltoastrelid FROM pg_class WHERE oid=r)<>0 AND NOT EXISTS (
      SELECT FROM pg_class base JOIN pg_class toast ON toast.oid=base.reltoastrelid
      JOIN pg_namespace n ON n.oid=toast.relnamespace
      WHERE base.oid=r AND n.nspname='pg_toast' AND toast.relkind='t' AND toast.relpersistence='p'
        AND toast.relowner=base.relowner AND toast.relacl IS NULL AND NOT toast.relhasrules
        AND NOT toast.relrowsecurity AND NOT toast.relforcerowsecurity AND NOT toast.relispartition
    ))
    OR ((SELECT reltoastrelid FROM pg_class WHERE oid=r)<>0 AND (SELECT count(*) FROM pg_index WHERE indrelid=(SELECT reltoastrelid FROM pg_class WHERE oid=r))<>1)
    OR ((SELECT reltoastrelid FROM pg_class WHERE oid=r)<>0 AND NOT EXISTS (
      SELECT FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid
      JOIN pg_namespace n ON n.oid=ix.relnamespace
      WHERE i.indrelid=(SELECT reltoastrelid FROM pg_class WHERE oid=r)
        AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready
        AND ix.relkind='i' AND ix.relowner=(SELECT relowner FROM pg_class WHERE oid=r) AND n.nspname='pg_toast'
    ))
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=(SELECT reltoastrelid FROM pg_class WHERE oid=r))
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=(SELECT reltoastrelid FROM pg_class WHERE oid=r))
    OR EXISTS (SELECT FROM pg_statistic_ext WHERE stxrelid IN (r,(SELECT reltoastrelid FROM pg_class WHERE oid=r)))
    OR EXISTS (SELECT FROM pg_publication_rel WHERE prrelid IN (r,(SELECT reltoastrelid FROM pg_class WHERE oid=r)))
    OR EXISTS (SELECT FROM pg_publication WHERE puballtables)
    OR EXISTS (
      SELECT FROM pg_description x WHERE
        (x.classoid='pg_class'::regclass AND x.objoid=r AND x.objsubid<>0)
        OR (x.classoid='pg_class'::regclass AND x.objoid IN (
          SELECT indexrelid FROM pg_index WHERE indrelid IN (r,(SELECT reltoastrelid FROM pg_class WHERE oid=r))
          UNION SELECT reltoastrelid FROM pg_class WHERE oid=r))
        OR (x.classoid='pg_type'::regclass AND x.objoid IN (SELECT oid FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r) OR oid=(SELECT typarray FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r))))
        OR (x.classoid='pg_constraint'::regclass AND x.objoid IN (SELECT oid FROM pg_constraint WHERE conrelid=r))
        OR (x.classoid='pg_attrdef'::regclass AND x.objoid IN (SELECT oid FROM pg_attrdef WHERE adrelid=r))
    )
    OR EXISTS (
      SELECT FROM pg_seclabel x WHERE
        (x.classoid='pg_class'::regclass AND (x.objoid=r OR x.objoid IN (
          SELECT indexrelid FROM pg_index WHERE indrelid IN (r,(SELECT reltoastrelid FROM pg_class WHERE oid=r))
          UNION SELECT reltoastrelid FROM pg_class WHERE oid=r)))
        OR (x.classoid='pg_type'::regclass AND x.objoid IN (SELECT oid FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r) OR oid=(SELECT typarray FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r))))
        OR (x.classoid='pg_constraint'::regclass AND x.objoid IN (SELECT oid FROM pg_constraint WHERE conrelid=r))
        OR (x.classoid='pg_attrdef'::regclass AND x.objoid IN (SELECT oid FROM pg_attrdef WHERE adrelid=r))
    )
    OR EXISTS (
      SELECT FROM pg_depend d
      WHERE d.refclassid='pg_class'::regclass AND d.refobjid=r
        AND NOT (
          (d.classid='pg_type'::regclass AND d.objsubid=0 AND d.deptype='i'
           AND d.objid=(SELECT reltype FROM pg_class WHERE oid=r))
          OR (d.classid='pg_class'::regclass AND d.objsubid=0 AND d.refobjsubid=0 AND d.deptype='i'
              AND d.objid=(SELECT reltoastrelid FROM pg_class WHERE oid=r))
          OR (d.classid='pg_constraint'::regclass AND d.objsubid=0 AND d.deptype IN ('a','i')
              AND EXISTS (SELECT FROM pg_constraint c WHERE c.oid=d.objid AND c.conrelid=r AND c.contype='p'))
          OR (d.classid='pg_attrdef'::regclass AND d.objsubid=0 AND d.deptype='a'
              AND EXISTS (SELECT FROM pg_attrdef a WHERE a.oid=d.objid AND a.adrelid=r))
          OR (d.classid='pg_class'::regclass AND d.objsubid=0 AND d.deptype IN ('a','i')
              AND EXISTS (SELECT FROM pg_index i WHERE i.indexrelid=d.objid AND i.indrelid=r AND i.indisprimary))
        )
    )
    OR EXISTS (
      SELECT FROM pg_depend d
      WHERE d.refclassid='pg_class'::regclass
        AND d.refobjid=(SELECT reltoastrelid FROM pg_class WHERE oid=r)
        AND NOT (d.classid='pg_class'::regclass AND d.objsubid=0 AND d.deptype='a'
          AND EXISTS (SELECT FROM pg_index i WHERE i.indexrelid=d.objid
            AND i.indrelid=d.refobjid AND i.indisprimary AND i.indisunique))
    )
    -- Reject unexpected indirect dependents on the PK index and row types as well.
    OR EXISTS (
      SELECT FROM pg_depend d
      WHERE d.refclassid='pg_class'::regclass
        AND d.refobjid IN (SELECT indexrelid FROM pg_index WHERE indrelid=r AND indisprimary)
    )
    OR EXISTS (
      SELECT FROM pg_depend d
      WHERE d.refclassid='pg_type'::regclass
        AND d.refobjid=(SELECT reltype FROM pg_class WHERE oid=r)
        AND NOT (d.classid='pg_type'::regclass AND d.objsubid=0 AND d.refobjsubid=0 AND d.deptype='i'
          AND d.objid=(SELECT typarray FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r)))
    )
    OR EXISTS (
      SELECT FROM pg_depend d
      WHERE d.refclassid='pg_type'::regclass
        AND d.refobjid=(SELECT typarray FROM pg_type WHERE oid=(SELECT reltype FROM pg_class WHERE oid=r))
    ) THEN
  RAISE EXCEPTION '0172 unexpected dependency, rule, statistics, publication, comment or security label; manual investigation required';
 END IF;
END $verify$;
DROP TABLE "YMES".tblqcreasonsubtypebasis RESTRICT;
COMMIT;
