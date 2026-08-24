USE [SalesBuzzDb];

SELECT
    RoleID,
    KeyID,
    CanRead,
    CanInsert,
    CanUpdate,
    CanDelete,
    CanExecute
FROM dbo.HH_SA_RolePermissions
ORDER BY RoleID, KeyID;