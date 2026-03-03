--exec usp_GetDropdownList @organizationID = 1,@searchText = '' ,@CurrentUserId=1 ,@PortalType='Client'
CREATE   PROCEDURE [dbo].[usp_GetDropdownList]   
    @OrganizationID INT,  
    @SearchText NVARCHAR(100),
	@CurrentUserId INT,
	@PortalType NVARCHAR(50)
AS  
BEGIN  
    SET NOCOUNT ON;  
  
    DECLARE @SearchPattern NVARCHAR(102) = '%' + @SearchText + '%';  
  
    CREATE TABLE #DropdownResponse  
    (  
        UserId INT,  
        Value NVARCHAR(250),  
        UserType INT  
    );  
  
    INSERT INTO #DropdownResponse (UserId, Value, UserType)  
    SELECT   
        usr.UserId,  
        CONCAT(usr.FirstName, ' ', usr.LastName),  
        usr.RoleId  
    FROM org.[User] usr  
    WHERE usr.OrganizationId = @OrganizationID  
      AND (usr.FirstName + ' ' + usr.LastName) LIKE @SearchPattern 
	  AND usr.UserId != @CurrentUserId
	  AND (@PortalType != 'Client' OR usr.RoleId != 4);
  
    SELECT UserId, Value, UserType  
    FROM #DropdownResponse;  
  
    DROP TABLE #DropdownResponse;  
END;