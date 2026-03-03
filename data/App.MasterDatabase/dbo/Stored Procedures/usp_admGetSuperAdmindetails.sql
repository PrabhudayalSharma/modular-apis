CREATE PROCEDURE [dbo].[usp_admGetSuperAdmindetails]
(
	@pageNumber INT
	, @pageSize INT
	, @sortColumn VARCHAR(100) = 'LastModifiedOn'
	, @sortOrder VARCHAR(10) = ''
	, @searchText VARCHAR(250) = ''
)
AS
BEGIN
	SELECT * FROM 
	(
		SELECT	SuperAdminLoginId
				, FirstName
				, MiddleName
				, LastName
				, [dbo].[udf_DecryptText](guid, UserName) [UserName]
				, [dbo].[udf_DecryptText](guid, password) [password]
				, RoleId
				, PhoneNumber
				, Email
				, CreatedBy
				, CreatedOn
				, CreatedIpAddress
				, LastModifiedBy
				, ISNULL(LastModifiedOn, CreatedOn) LastModifiedOn
				, LastModifiedIpAddress
				, IsActive
				, IsDeleted
				, DeletedBy
				, DeletedOn
				, IsBlock
				, DeletedIpAddress
				, IsAuditLogsAccess
				, IsDatabaseAccess
				, IsConfigurationsAccess
				, IsFaqListAccess
				, IsLoginLogsAccess
				, IsOrganizationAccess
				, IsOrganizationRequestAccess
				, IsSupportAccess
				, IsUsersAccess
				, COUNT(CASE WHEN IsActive = 1 OR IsActive = 0 AND IsDeleted = 0 THEN 1 END) OVER () AS total_record
		FROM	[dbo].[SuperAdmin]
	) org      
	WHERE	ISNULL(org.IsDeleted, 0) = 0
			AND ((ISNULL(@searchText, '') <> ''
			AND (ORG.FirstName LIKE '%' + @searchText + '%'
					OR ORG.MiddleName LIKE '%' + @searchText + '%'
					OR ORG.LastName LIKE '%' + @searchText + '%'    
					OR ORG.[UserName] LIKE '%' + @searchText + '%'
					OR ORG.Email LIKE '%' + @searchText + '%'
			)) OR ISNULL(@searchText, '') = '')
	ORDER BY (CASE WHEN @sortcolumn = 'FirstName' AND @sortorder = 'asc' THEN org.[FirstName]  END  ) ASC ,      
	(CASE WHEN @sortcolumn = 'FirstName'   AND @sortorder = 'desc' THEN org.[FirstName]  END  ) DESC  ,       
	(CASE WHEN @sortcolumn = 'MiddleName' AND @sortorder = 'asc' THEN org.[MiddleName]  END  ) ASC ,      
	(CASE WHEN @sortcolumn = 'MiddleName' AND @sortorder = 'desc'  THEN org.[MiddleName]  END ) DESC  ,    
	(CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'asc'  THEN org.[LastName]  END ) ASC  ,    
	(CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'desc'  THEN org.[LastName]  END ) DESC  ,    
	(CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'asc'  THEN org.[Email]  END ) ASC  ,    
	(CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'desc'  THEN org.[Email]  END ) DESC  ,    
	(CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'asc' THEN org.[UserName]  END ) ASC ,      
	(CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'desc' THEN org.[UserName]  END ) DESC,      
	(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC      
	OFFSET @pagesize * (@pagenumber - 1) ROWS
	FETCH NEXT @pagesize ROWS ONLY;
END