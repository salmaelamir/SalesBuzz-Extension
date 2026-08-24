IF NOT EXISTS (
    SELECT 1
    FROM dbo.HH_SA_RolePermissions
    WHERE RoleID = 'user'
      AND KeyID = 'products'
)
BEGIN
    INSERT INTO dbo.HH_SA_RolePermissions
    (
        RoleID,
        KeyID,
        CanRead,
        CanInsert,
        CanUpdate,
        CanDelete,
        CanExecute,
        CreatedOn,
        Createdby
    )
    VALUES
    (
        'user',
        'products',
        1,
        1,
        1,
        1,
        0,
        GETDATE(),
        'system'
    );
END
ELSE
BEGIN
    UPDATE dbo.HH_SA_RolePermissions
    SET
        CanRead = 1,
        CanInsert = 1,
        CanUpdate = 1,
        CanDelete = 1
    WHERE RoleID = 'user'
      AND KeyID = 'products';
END;

SELECT *
FROM dbo.HH_SA_RolePermissions
WHERE RoleID = 'user'
  AND KeyID = 'products';

  SELECT
    userName,
    [password],
    EncPassword,
    RoleID,
    BUID,
    InActive
FROM dbo.loginusers
WHERE userName = 'salma_test';