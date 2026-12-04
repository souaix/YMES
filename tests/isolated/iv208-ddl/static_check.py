"""Static metadata-to-SQL comparison only; never connects to a database."""
import hashlib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[3]
source = root / "database/reference/mestest_officepc_20261204"
candidate = root / "database/migrations/candidates/iv208_material_out.sql"
sql = candidate.read_text(encoding="utf-8")
names = ["TBLINVMATERIALOUTBASIS", "TBLINVMATERIALOUTDETAIL", "TBLINVMATERIALOUTCOMPONENT"]
assert len(re.findall(r'^CREATE TABLE ', sql, re.M)) == len(names)
assert re.search(r"BEGIN;\s*DO \$draft\$ BEGIN RAISE EXCEPTION", sql)
assert "current_setting('server_encoding') <> 'UTF8'" in sql
assert not re.search(r'^\s*(GRANT|REVOKE|DROP|ALTER|INSERT|UPDATE|DELETE)\b', sql, re.I | re.M)
assert "IF NOT EXISTS" not in sql.upper()

for name in names:
    path = source / f"oracle_MESTEST_{name}_metadata.json"
    raw = path.read_bytes()
    meta = json.loads(raw.decode("utf-8-sig"))
    assert meta["owner"] == "MESTEST" and meta["table"] == name
    for key in ("table_visibility", "columns", "constraints", "constraint_columns", "indexes", "index_columns", "index_expressions", "triggers", "nls_database_parameters"):
        assert meta[key]["status"] == "OK", (name, key)
    assert len(meta["table_visibility"]["rows"]) == 1
    assert all(item["result"]["status"] == "OK" for item in meta["ddl"])
    nls = {r["PARAMETER"]: r["VALUE"] for r in meta["nls_database_parameters"]["rows"]}
    assert nls["NLS_CHARACTERSET"] == "AL32UTF8"
    assert not meta["triggers"]["rows"] and not meta["index_expressions"]["rows"]
    constraints = meta["constraints"]["rows"]
    pk = [r for r in constraints if r["CONSTRAINT_TYPE"] == "P"]
    assert len(pk) == 1
    for constraint in constraints:
        assert constraint["CONSTRAINT_TYPE"] in ("P", "C"), (name, constraint)
        if constraint["CONSTRAINT_TYPE"] == "C":
            assert re.fullmatch(r'"[A-Z0-9_]+" IS NOT NULL', constraint["SEARCH_CONDITION"] or ""), (name, constraint)
    match = re.search(rf'^CREATE TABLE "YMES"\."{name.lower()}" \(\n(.*?)\n\);', sql, re.M | re.S)
    assert match, name
    body = match.group(1)
    lines = body.splitlines()
    actual_columns = [re.match(r'^\s+"([a-z0-9_]+)"\s', line).group(1) for line in lines if re.match(r'^\s+"([a-z0-9_]+)"\s', line)]
    cols = meta["columns"]["rows"]
    assert actual_columns == [col["COLUMN_NAME"].lower() for col in cols], name
    for col, line in zip(cols, lines):
        field = col["COLUMN_NAME"].lower()
        typ = col["DATA_TYPE"]
        if typ == "VARCHAR2":
            assert col["CHAR_USED"] == "B" and col["CHAR_LENGTH"] == col["DATA_LENGTH"]
            length = int(col["DATA_LENGTH"])
            expected_type = f'varchar({length})'
            assert f'CHECK (octet_length("{field}") <= {length})' in line, (name, field)
            assert (f'CHECK ("{field}" <> \'\')' in line) == (col["NULLABLE"] == "N"), (name, field)
        elif typ == "NUMBER":
            expected_type = f'numeric({int(col["DATA_PRECISION"])},{int(col["DATA_SCALE"])})'
            assert f'CHECK ("{field}" <> \'NaN\'::numeric)' in line, (name, field)
        elif typ == "DATE":
            expected_type = 'timestamp(0) without time zone'
            assert f'CHECK (isfinite("{field}"))' in line, (name, field)
        elif typ == "CLOB":
            expected_type = 'text'
        else:
            raise AssertionError((name, field, typ))
        assert f'"{field}" {expected_type}' in line, (name, field, expected_type)
        assert (' NOT NULL' in line) == (col["NULLABLE"] == "N"), (name, field)
        default = col["DATA_DEFAULT"]
        parsed = re.search(r"\bDEFAULT\s+('N/A'|-?\d+)(?=\s|,|$)", line)
        assert (parsed.group(1) if parsed else None) == (default.strip() if default is not None else None), (name, field)
    key = pk[0]["CONSTRAINT_NAME"]
    keys = sorted((r for r in meta["constraint_columns"]["rows"] if r["CONSTRAINT_NAME"] == key), key=lambda r: int(r["POSITION"]))
    pk_sql = ', '.join('"' + r["COLUMN_NAME"].lower() + '"' for r in keys)
    assert f'CONSTRAINT "{key.lower()}" PRIMARY KEY ({pk_sql})' in body, name
    assert len(meta["indexes"]["rows"]) == 1 and meta["indexes"]["rows"][0]["INDEX_NAME"] == pk[0]["INDEX_NAME"]
    index = meta["indexes"]["rows"][0]
    assert index["UNIQUENESS"] == "UNIQUE" and index["INDEX_TYPE"] == "NORMAL"
    index_cols = sorted(meta["index_columns"]["rows"], key=lambda r: int(r["COLUMN_POSITION"]))
    assert [r["COLUMN_NAME"] for r in index_cols] == [r["COLUMN_NAME"] for r in keys]
    assert all(r["INDEX_NAME"] == index["INDEX_NAME"] and r["DESCEND"] == "ASC" for r in index_cols)
    print(f"PASS {name}: {len(cols)} columns, PK {len(keys)}, metadata sha256 {hashlib.sha256(raw).hexdigest()}")

print("PASS candidate fail-closed, 3 tables and no grants; static only, no DB")
