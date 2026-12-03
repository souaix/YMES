from pathlib import Path
import hashlib, os, subprocess

# Assertions below are part of the destructive-fixture safety checks.
# Fail closed instead of allowing `python -O` to remove those checks.
if not __debug__:
    raise RuntimeError('Python optimization is not supported for this isolated test')

base = Path(r'D:\YMes\.tools\pg14-local-qa-20261202')
run = base / 'qc218-product-reason-qa'
env = os.environ.copy()
env['PGPASSFILE'] = str(run / 'pgpass.txt')
args = [str(base / 'binaries/pgsql/bin/psql.exe'), '-X', '-A', '-t', '-v', 'ON_ERROR_STOP=1', '-h', '127.0.0.1', '-p', '15583', '-U', 'postgres', '-d', 'ymes']
def sql(value, success=True):
    p = subprocess.run(args, input=value, text=True, capture_output=True, env=env)
    if (p.returncode == 0) != success:
        raise RuntimeError('unexpected SQL outcome: ' + p.stderr[-2000:])
    return p.stdout.strip(), p.stderr.strip()
def one(value): return sql(value)[0]

ident = (run / 'cluster-id.txt').read_text().strip()
actual = one("SELECT (pg_control_system()).system_identifier::text||'|'||host(inet_server_addr())||'|'||inet_server_port()||'|'||current_database()||'|'||current_setting('data_directory')")
assert ident.isdigit() and ident != '7483802566828922547'
assert actual == ident + '|127.0.0.1|15583|ymes|D:/YMes/.tools/pg14-local-qa-20261202/qc218-product-reason-qa/data'
p = Path(__file__).resolve().with_name('review-only.sql')
raw = p.read_bytes(); candidate = raw.decode('utf-8')
assert hashlib.sha256(raw).hexdigest() == '371197603ae8c4d1da7e139c4824edbe8ee92403d8bb881be7914980438a4300'
print('review-only SHA-256 verified')
reject = " RAISE EXCEPTION 'QC218 REVIEW ONLY: unconditional rejection'; -- REVIEW_ONLY_REJECT\n"
assert candidate.count(reject)==1
subs = {"current_setting('port')<>'5432'":"current_setting('port')<>'15583'", "'/var/lib/postgresql/14/main'":"'D:/YMes/.tools/pg14-local-qa-20261202/qc218-product-reason-qa/data'", '7483802566828922547':ident}
qa_without_reject = candidate.replace(reject, '', 1)
qa = qa_without_reject
for old,new in subs.items():
    assert qa.count(old)==1
    qa=qa.replace(old,new)
sql('CREATE ROLE ymes_app; CREATE SCHEMA "YMES"; CREATE SCHEMA otherqa;')
_,err=sql(candidate,False); assert 'REVIEW ONLY: unconditional rejection' in err
assert one("SELECT to_regclass('\"YMES\".tblqcitemprdreasonmap') IS NULL")=='t'
permissive=subprocess.run(args+['-v','ON_ERROR_STOP=0'],input=candidate,text=True,capture_output=True,env=env)
assert 'REVIEW ONLY: unconditional rejection' in permissive.stderr
assert one("SELECT to_regclass('\"YMES\".tblqcitemprdreasonmap') IS NULL")=='t'
print('PASS unconditional rejection also aborts transaction when psql continues')
_,err=sql(qa_without_reject,False); assert 'QC218 wrong database' in err
print('PASS unconditional rejection and original identity guard')
sql('CREATE TABLE otherqa.tbl_qc_item_prd_reason_map(x int);')
_,err=sql(qa,False); assert 'same-name or alias' in err
assert one("SELECT to_regclass('otherqa.tbl_qc_item_prd_reason_map') IS NOT NULL")=='t'
sql('DROP TABLE otherqa.tbl_qc_item_prd_reason_map;')
sql('CREATE TABLE otherqa.pk_tbl_qcitemprdreasonmap(x int);')
_,err=sql(qa,False); assert 'same-name or alias' in err
sql('DROP TABLE otherqa.pk_tbl_qcitemprdreasonmap;')
print('PASS cross-schema table and PK alias rejected')
sql('ALTER DEFAULT PRIVILEGES IN SCHEMA "YMES" GRANT SELECT ON TABLES TO ymes_app;')
_,err=sql(qa,False); assert 'structure, ownership or privileges differ' in err
assert one("SELECT to_regclass('\"YMES\".tblqcitemprdreasonmap') IS NULL")=='t'
sql('ALTER DEFAULT PRIVILEGES IN SCHEMA "YMES" REVOKE SELECT ON TABLES FROM ymes_app;')
print('PASS unexpected default ACL rolls back entire transaction')
sql(qa)
assert one("SELECT count(*) FROM pg_attribute WHERE attrelid='\"YMES\".tblqcitemprdreasonmap'::regclass AND attnum>0 AND NOT attisdropped")=='7'
assert one("SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid='\"YMES\".tblqcitemprdreasonmap'::regclass AND contype='p'")=='PRIMARY KEY (qcitemno, productno, reasonno)'
assert one("SELECT count(*) FROM pg_attrdef WHERE adrelid='\"YMES\".tblqcitemprdreasonmap'::regclass")=='0'
assert one("SELECT has_table_privilege('ymes_app','\"YMES\".tblqcitemprdreasonmap','SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')")=='f'
oid=one("SELECT '\"YMES\".tblqcitemprdreasonmap'::regclass::oid")
_,err=sql(qa,False); assert 'same-name or alias' in err
assert oid==one("SELECT '\"YMES\".tblqcitemprdreasonmap'::regclass::oid")
print('PASS source structure, absent app rights and rerun preserves OID')
rollback=Path(__file__).resolve().with_name('rollback.sql').read_text(encoding='utf-8')
_,err=sql(rollback,False); assert 'rollback is intentionally disabled' in err
assert oid==one("SELECT '\"YMES\".tblqcitemprdreasonmap'::regclass::oid")
print('PASS disabled rollback preserves table')
