-- Read-only verification for migration 0133.
BEGIN READ ONLY;

SELECT table_name,
       has_table_privilege('ymes_app', format('%I.%I','YMES',table_name), 'SELECT') AS can_select,
       has_table_privilege('ymes_app', format('%I.%I','YMES',table_name), 'INSERT') AS can_insert,
       has_table_privilege('ymes_app', format('%I.%I','YMES',table_name), 'UPDATE') AS can_update,
       has_table_privilege('ymes_app', format('%I.%I','YMES',table_name), 'DELETE') AS can_delete
FROM information_schema.tables
WHERE table_schema='YMES'
  AND table_name IN (
      'tblwipmolinepackl1','tblwipmolinepackl2','tblwipmolinepackl3',
      'tblwipmolinepackl4','tblwipmolinepackl5','tblwipmolinepackl6',
      'tblwipmolinepackl1detail','tblwipmolinepackl2detail','tblwipmolinepackl3detail',
      'tblwipmolinepackl4detail','tblwipmolinepackl5detail','tblwipmolinepackl6detail',
      'tblwipmolinepackrelation'
  )
ORDER BY table_name;

SELECT has_schema_privilege('ymes_app','YMES','CREATE') AS can_create_in_ymes;
COMMIT;
