/*    
Author        : Girish S.    
Created Date  :     
Modified Date :    
Purpose       : to save/approve/delete the organization request     
Description   : New request: status 'Inprogress' with requtesttype new     
                Approve request   : status 'Approved' with requtesttype new     
--exec usp_admGetdabasedetails  1,10,'','',''    
*/    
    
    
CREATE   PROCEDURE [dbo].[usp_admGetdabasedetails] --1,10
    @pageNumber INT,
    @pageSize INT,
    @sortColumn VARCHAR(100) = 'LastModifiedOn',
    @sortOrder VARCHAR(10) = 'desc',   -- Default to descending order (newest first)
    @searchText VARCHAR(250) = ''
AS
BEGIN
    -- Ensure the parameters are safe to use
    SET @sortColumn = ISNULL(@sortColumn, 'CreatedOn');
    SET @sortOrder = ISNULL(@sortOrder, 'desc');

    -- Select query with total record count and decryption for UserName and Password
    SELECT * FROM (
        SELECT 
            DatabaseDetailId,
            ServerName,
            DatabaseName,
            [dbo].[udf_DecryptText](guid, UserName) AS [UserName],
            [dbo].[udf_DecryptText](guid, password) AS [password],
            ConnectionString,
            IsCentralised,
            CreatedBy,
            CreatedOn,
            CreatedIpAddress,
            LastModifiedBy,
            ISNULL(LastModifiedOn, CreatedOn) AS LastModifiedOn,
            LastModifiedIpAddress,
            IsActive,
            IsDeleted,
            DeletedBy,
            DeletedOn,
            DeletedIpAddress,
            COUNT(CASE WHEN IsActive IN (0, 1) AND IsDeleted = 0 THEN 1 END) OVER () AS totalrecords
        FROM dbo.OrganizationDatabaseDetail
    ) AS org
    WHERE ISNULL(org.IsDeleted, 0) = 0
      AND (
          ISNULL(@searchText, '') = '' OR
          (org.ServerName LIKE '%' + @searchText + '%' OR
           org.DatabaseName LIKE '%' + @searchText + '%' OR
           org.[UserName] LIKE '%' + @searchText + '%')
      )
    -- Sorting logic: Default to newest data first by LastModifiedOn or CreatedOn
    ORDER BY 
        CASE 
            WHEN @sortColumn = 'ServerName' AND @sortOrder = 'asc' THEN org.[ServerName]
        END ASC, 
        CASE 
            WHEN @sortColumn = 'ServerName' AND @sortOrder = 'desc' THEN org.[ServerName]
        END DESC, 
        CASE 
            WHEN @sortColumn = 'DatabaseName' AND @sortOrder = 'asc' THEN org.[DatabaseName]
        END ASC, 
        CASE 
            WHEN @sortColumn = 'DatabaseName' AND @sortOrder = 'desc' THEN org.[DatabaseName]
        END DESC, 
        CASE 
            WHEN @sortColumn = 'UserName' AND @sortOrder = 'asc' THEN org.[UserName]
        END ASC, 
        CASE 
            WHEN @sortColumn = 'UserName' AND @sortOrder = 'desc' THEN org.[UserName]
        END DESC, 
        CASE 
            WHEN @sortColumn = 'LastModifiedOn' THEN org.[LastModifiedOn]  -- Always sort by most recent data if no other column is specified
        END DESC
    OFFSET @pageSize * (@pageNumber - 1) ROWS
    FETCH NEXT @pageSize ROWS ONLY;
END