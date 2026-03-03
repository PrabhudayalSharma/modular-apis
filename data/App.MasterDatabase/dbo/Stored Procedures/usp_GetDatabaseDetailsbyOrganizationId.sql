CREATE    PROCEDURE [dbo].[usp_GetDatabaseDetailsByOrganizationId] 
 @OrganizationsDetailId INT = 0  
AS  
BEGIN  
 SET NOCOUNT ON;  
  
 SELECT t.DatabaseDetailId,t.ServerName,t.DatabaseName,t.ConnectionString ,[dbo].[udf_DecryptText](t.guid, t.UserName) As UserName,[dbo].[udf_DecryptText](t.guid, t.Password) As Password
 FROM [dbo].[OrganizationDatabaseDetail] t  
   JOIN [dbo].[OrganizationsDetail] org  
    ON t.[DatabaseDetailId] = org.[DatabaseDetailId]  
 WHERE org.[OrganizationId] = @OrganizationsDetailId  
   AND t.[IsDeleted] = 0  
   AND org.[IsDeleted] = 0;  
END