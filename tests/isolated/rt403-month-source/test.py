"""Synthetic SQL translation of RT403's visible source; not an Oracle or MSSQL integration test."""
import sqlite3


def main():
    db = sqlite3.connect(":memory:")
    db.executescript("""
        CREATE TABLE op (opno TEXT, psno TEXT);
        CREATE TABLE lot (baselotno TEXT, customerno TEXT, orglotno TEXT,
                          inputqty INTEGER, wipdate TEXT, priority INTEGER, mono TEXT);
        CREATE TABLE product (productno TEXT, productname TEXT, curversion INTEGER);
        CREATE TABLE log (inventoryno TEXT, opno TEXT, baselotno TEXT, productno TEXT,
                          lotno TEXT, qty INTEGER, stockinstatus INTEGER, inputdate TEXT);
        INSERT INTO op VALUES ('OP-A', 'PS-A');
        INSERT INTO lot VALUES ('BASE-A', 'CUS-A', 'ORG-A', 20, '2026-12-01 08:15:00', 1, 'MO-A');
        INSERT INTO product VALUES ('P-A', 'Name-A', 1), ('P-A', 'Name-B', 1),
                                   ('P-NULL', 'Null-Qty', 1);
        INSERT INTO log VALUES
          ('I-1', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 10, 0, '2026-12-01 09:00:00'),
          ('I-2', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 2, 1, '2026-12-01 09:00:00'),
          ('I-3', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 3, 1, '2026-12-01 10:30:00'),
          ('I-4', 'OP-A', 'BASE-MISSING', 'P-MISSING', 'LOT-B', 5, 0, '2026-12-01 11:00:00'),
          (NULL,  'OP-A', 'BASE-A', 'P-A', 'LOT-A', 4, 0, '2026-12-02 09:00:00'),
          ('I-5', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', NULL, 0, '2026-12-01 13:00:00'),
          ('I-6', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 2, NULL, '2026-12-01 14:00:00'),
          ('I-7', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 9, 0, NULL),
          ('I-8', 'OP-A', 'BASE-A', 'P-A', 'LOT-A', 1, 0, '2026-12-01 07:45:00'),
          ('I-9', 'OP-A', 'BASE-A', 'P-NULL', 'LOT-C', NULL, 0, '2026-12-01 15:00:00');
    """)

    # Equivalent ANSI joins and date extraction for the two visible source branches.
    # The SQL engine here is SQLite, not the source database.
    base = """
      FROM log a LEFT JOIN op b ON a.opno=b.opno
      LEFT JOIN lot c ON a.baselotno=c.baselotno
      LEFT JOIN product d ON a.productno=d.productno
      WHERE d.curversion=1 AND strftime('%Y/%m',a.inputdate)='2026/12'
    """
    group = """ GROUP BY b.psno,c.customerno,a.productno,d.productname,
                           strftime('%Y/%m/%d',a.inputdate)
                  ORDER BY a.productno,d.productname,strftime('%Y/%m/%d',a.inputdate)"""
    select = """SELECT b.psno,c.customerno,a.productno,d.productname,
                       strftime('%Y/%m/%d',a.inputdate),
                       SUM(CASE WHEN a.stockinstatus=1 THEN -a.qty ELSE a.qty END)"""
    oracle_groups = db.execute(select + base + group).fetchall()
    mssql_groups = db.execute(select + base + " AND a.inventoryno IS NOT NULL" + group).fetchall()

    # SQL groups by name, then visible Core merges day groups by product/PS/customer.
    def pivot(groups):
        days = {}
        for ps, customer, product, _name, day, qty in groups:
            if product != 'P-A':
                continue  # Inspect the all-NULL group separately, as Core null handling is distinct.
            key = (ps, customer, product, day)
            days[key] = days.get(key, 0) + qty
        return days

    oracle_days = pivot(oracle_groups)
    mssql_days = pivot(mssql_groups)
    key1 = ('PS-A', 'CUS-A', 'P-A', '2026/12/01')
    key2 = ('PS-A', 'CUS-A', 'P-A', '2026/12/02')
    assert oracle_days == {key1: 16, key2: 8}, oracle_days
    assert mssql_days == {key1: 16}, mssql_days
    assert sum(oracle_days.values()) == 24 and sum(mssql_days.values()) == 16
    assert {row[3] for row in oracle_groups if row[2] == 'P-A'} == {'Name-A', 'Name-B'}
    assert not any(row[2] == 'P-MISSING' for row in oracle_groups)
    assert [row[5] for row in oracle_groups if row[2] == 'P-NULL'] == [None]

    detail = """
      SELECT a.productno,a.lotno,a.inputdate,
             SUM(CASE WHEN a.stockinstatus=1 THEN -a.qty ELSE a.qty END),
             c.wipdate
      FROM log a LEFT JOIN op b ON a.opno=b.opno
      LEFT JOIN lot c ON a.baselotno=c.baselotno
      WHERE strftime('%Y/%m/%d',a.inputdate)='2026/12/01'
    """
    detail_group = """ GROUP BY b.psno,c.customerno,a.productno,c.orglotno,a.lotno,
                       c.inputqty,c.wipdate,a.inputdate,c.priority,c.mono
                       ORDER BY a.productno,a.inputdate"""
    rows = db.execute(detail + detail_group).fetchall()
    by_key = {(p, t): (q, wip) for p, _lot, t, q, wip in rows}
    assert by_key[('P-A', '2026-12-01 09:00:00')][0] == 8  # same group: 10 - 2
    assert by_key[('P-A', '2026-12-01 10:30:00')][0] == -3
    assert by_key[('P-A', '2026-12-01 13:00:00')][0] is None
    assert by_key[('P-A', '2026-12-01 14:00:00')][0] == 2  # NULL status takes ELSE
    assert by_key[('P-MISSING', '2026-12-01 11:00:00')] == (5, None)

    # Oracle DATE subtraction in hours vs SQL Server DATEDIFF(hour) boundary count.
    differences = db.execute("""
      SELECT a.inputdate,
             round((julianday(a.inputdate)-julianday(c.wipdate))*24,2),
             (CAST(strftime('%s',a.inputdate) AS INTEGER)/3600) -
             (CAST(strftime('%s',c.wipdate) AS INTEGER)/3600)
      FROM log a JOIN lot c ON a.baselotno=c.baselotno
      WHERE a.inventoryno IN ('I-1','I-3','I-8') ORDER BY a.inputdate
    """).fetchall()
    assert differences == [('2026-12-01 07:45:00', -0.5, -1),
                           ('2026-12-01 09:00:00', 0.75, 1),
                           ('2026-12-01 10:30:00', 2.25, 2)], differences
    print('RT403 synthetic SQL cases passed')
    db.close()


if __name__ == '__main__':
    main()
