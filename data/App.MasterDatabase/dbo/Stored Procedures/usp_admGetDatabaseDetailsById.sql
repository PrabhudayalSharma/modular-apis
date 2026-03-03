CREATE   PROCEDURE dbo.usp_admGetDatabaseDetailsById  
    @DatabaseDetailId INT  
AS  
BEGIN     SET NOCOUNT ON;     SELECT   
            DatabaseDetailId,  
            ServerName,  
            DatabaseName,  
            [dbo].[udf_DecryptText](guid, UserName) AS [UserName],  
            [dbo].[udf_DecryptText](guid, password) AS [Password],  
            ConnectionString,  
            IsCentralised,  
            CreatedBy,  
            CreatedOn,  
            CreatedIpAddress,  
            LastModifiedBy,  
            LastModifiedOn,  
           LastModifiedIpAddress,         IsActive,         IsDeleted,         DeletedBy,         DeletedOn,         DeletedIpAddress     FROM dbo.OrganizationDatabaseDetail     WHERE DatabaseDetailId = @DatabaseDetailId        AND IsDeleted = 0        AND IsActive IN (0, 1); END;