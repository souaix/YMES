$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw (Join-Path $PSScriptRoot '../../src/YMes.Api/Wip/Wp502CandidateController.cs')
$start = $source.IndexOf('                SELECT a.lotno')
$end = $source.IndexOf('                """, conn, tx);', $start)
if ($start -lt 0 -or $end -lt 0) { throw 'WP502 candidate query not found' }
$query = $source.Substring($start, $end - $start).Replace('@lot', "'LOT'").Replace('@take', '101').Replace('@offset', '0')
$unicodeComposed = $query.Replace("'LOT'", "U&'\00e9'")
$unicodeDecomposed = $query.Replace("'LOT'", "U&'e\0301'")
$remote = @'
set -eu
p=$(mktemp -d /tmp/ymes-wp502-qa.XXXXXXXX)
case "$p" in /tmp/ymes-wp502-qa.*) ;; *) exit 10;; esac
chown postgres:postgres "$p"
cleanup(){ sudo -u postgres /usr/lib/postgresql/14/bin/pg_ctl -D "$p/data" -m fast stop >/dev/null 2>&1 || true; rm -rf -- "$p"; }
trap cleanup EXIT
sudo -u postgres /usr/lib/postgresql/14/bin/initdb -D "$p/data" -A trust --no-locale --encoding=UTF8 >/dev/null
sudo -u postgres /usr/lib/postgresql/14/bin/pg_ctl -D "$p/data" -o "-F -k $p -p 15499 -c listen_addresses=''" -w start >/dev/null
sudo -u postgres /usr/lib/postgresql/14/bin/psql -X -h "$p" -p 15499 -d postgres -v ON_ERROR_STOP=1 <<'SQL'
CREATE SCHEMA "YMES";
CREATE TABLE "YMES".tblwiplotbasis(baselotno text primary key,lotstate numeric,productno text,productversion text,customerno text);
CREATE TABLE "YMES".tblwiplotstate(lotno text,baselotno text,status numeric,lotserial text,areano text,psno text,processno text,processversion text,opno text,nodeid text,brno text,curqty numeric,curunitno text,sysqty numeric,sysunitno text,lotstamp numeric,linkname text,PRIMARY KEY(lotno,opno,status));
CREATE TABLE "YMES".tblopbasis(opno text PRIMARY KEY,partialmode numeric);
CREATE TABLE "YMES".tblprsprocessbasis(processno text,processversion text,partialtype numeric,primary key(processno,processversion));
CREATE TABLE "YMES".tblprdproductbasis(productno text,productversion text,primary key(productno,productversion));
CREATE TABLE "YMES".tblentcustomerbasis(customerno text primary key);
INSERT INTO "YMES".tblwiplotbasis VALUES('B',1,'P','1',NULL),('C',0,'P','1',NULL),('D',1,'P','2',NULL);
INSERT INTO "YMES".tblprdproductbasis VALUES('P','1');
INSERT INTO "YMES".tblopbasis VALUES('PART',1),('NORMAL',0),('OTHER',1);
INSERT INTO "YMES".tblprsprocessbasis VALUES('PROC','1',0),('PROC','2',2);
INSERT INTO "YMES".tblwiplotstate SELECT 'LOT',b,st,'S','A','PS','PROC',v,op,'N','BR',qty,'EA',1,'EA',1,ln FROM (VALUES
('B',0,'1','PART',1,NULL),('B',1,'1','PART',1,NULL),('B',4,'1','PART',1,NULL),
('B',4,'2','OTHER',1,NULL),('B',4,'1','NORMAL',1,'WAIT'),('B',1,'1','NORMAL',1,'HOLD'),
('B',4,'1','MISSING',1,NULL),('C',0,'1','ZERO',1,NULL),('D',0,'1','NOPRODUCT',1,NULL),
('B',2,'1','STATUS',1,NULL),('B',0,'1','QTY',0,NULL)) x(b,st,v,op,qty,ln);
INSERT INTO "YMES".tblwiplotstate SELECT U&'\00e9',baselotno,status,lotserial,areano,psno,processno,processversion,opno,nodeid,brno,curqty,curunitno,sysqty,sysunitno,lotstamp,linkname FROM "YMES".tblwiplotstate WHERE lotno='LOT' AND opno='PART' AND status=0;
INSERT INTO "YMES".tblwiplotstate SELECT U&'e\0301',baselotno,status,lotserial,areano,psno,processno,processversion,opno,nodeid,brno,curqty,curunitno,sysqty,sysunitno,lotstamp,linkname FROM "YMES".tblwiplotstate WHERE lotno='LOT' AND opno='PART' AND status=0;
CREATE TEMP TABLE candidate AS
QA_QUERY;
CREATE TEMP TABLE candidate_composed AS
QA_COMPOSED;
CREATE TEMP TABLE candidate_decomposed AS
QA_DECOMPOSED;
DO $$ DECLARE got text[]; BEGIN
SELECT array_agg(opno||':'||status ORDER BY opno,status) INTO got FROM candidate;
IF got IS DISTINCT FROM ARRAY['MISSING:4','NORMAL:1','OTHER:4','PART:0','PART:1']::text[] THEN RAISE EXCEPTION 'unexpected candidate results: %',got; END IF;
IF (SELECT count(*) FROM candidate WHERE lotno='LOT' AND opno='PART')<>2 THEN RAISE EXCEPTION 'lost same Lot multi-status rows'; END IF;
IF (SELECT count(*) FROM candidate_composed)<>1 OR (SELECT encode(convert_to(lotno,'UTF8'),'hex') FROM candidate_composed)<>'c3a9' THEN RAISE EXCEPTION 'composed key mismatch'; END IF;
IF (SELECT count(*) FROM candidate_decomposed)<>1 OR (SELECT encode(convert_to(lotno,'UTF8'),'hex') FROM candidate_decomposed)<>'65cc81' THEN RAISE EXCEPTION 'decomposed key mismatch'; END IF;
END $$;
SELECT 'isolated WP502 source query fixtures passed' AS result;
SQL
exit 0
'@
($remote.Replace('QA_QUERY', $query).Replace('QA_COMPOSED',$unicodeComposed).Replace('QA_DECOMPOSED',$unicodeDecomposed).Replace("`r", '') + "`n") | & 'D:\software\PuTTY\plink.exe' -batch -i "$env:USERPROFILE\Desktop\DigitalOcean.ppk" root@152.42.195.128 'bash -s'
if ($LASTEXITCODE -ne 0) { throw 'isolated WP502 QA failed' }
