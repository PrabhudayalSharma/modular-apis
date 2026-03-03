CREATE   PROCEDURE [dbo].[usp_GetAllOrgClientDocumentsList] --3,0,0,1,10     
    @clientId INT,
    @documentypeId INT,
    @orgMemberId INT,
    @pageNumber INT,
    @pageSize INT,
    @sortColumn VARCHAR(100) = 'LastModifiedOn',
    @sortOrder VARCHAR(10) = '',
    @searchText VARCHAR(250) = ''
AS
BEGIN
    SELECT *
    FROM (
        SELECT
            cd.ClientDocId,
            cd.ClientId,
            cd.DocumentTypeId,
            md.DocumentName,
            CONCAT(OM.FirstName, ' ', OM.LastName) AS ProviderName,
            cd.OrgMemberUserId,
            cd.DocumentExpirationDate,
            cd.DocumentTitle,
            cd.DocumentFrontImageUrl,
            cd.CreatedBy,
            cd.CreatedOn,
            cd.CreatedIpAddress,
            cd.LastModifiedBy,
            ISNULL(cd.LastModifiedOn, cd.CreatedOn) AS LastModifiedOn,
            cd.LastModifiedIpAddress,
            cd.IsActive,
            cd.IsDeleted,
            cd.DeletedBy,
            cd.DeletedOn,
            cd.DeletedIpAddress,
            COUNT(CASE WHEN cd.IsActive = 1 THEN 1 END) OVER () AS totalrecords
        FROM
            pat.ClientDocuments cd
        LEFT JOIN
            mst.MasterDocumentType md ON md.DocumentTypeId = cd.DocumentTypeId
        LEFT JOIN
            org.OrgMemberInfo OM ON OM.OrgMemberId = cd.OrgMemberUserId
        WHERE
            cd.ClientId = @clientId 
            AND (@documentypeId = 0 OR cd.DocumentTypeId = @documentypeId OR @documentypeId IS NULL) 
            AND (@orgMemberId = 0 OR cd.OrgMemberUserId = @orgMemberId OR @orgMemberId IS NULL)
            AND (cd.IsDeleted IS NULL OR cd.IsDeleted = 0)
            AND (
                (ISNULL(@searchText, '') <> '' AND 
                (
                    cd.DocumentTitle LIKE '%' + @searchText + '%' OR 
                    md.DocumentName LIKE '%' + @searchText + '%'
                )) 
                OR ISNULL(@searchText, '') = ''
            )
    ) org
    ORDER BY 
        (CASE WHEN @sortColumn = 'DocumentTitle' AND @sortOrder = 'asc' THEN org.DocumentTitle END) ASC,
        (CASE WHEN @sortColumn = 'DocumentTitle' AND @sortOrder = 'desc' THEN org.DocumentTitle END) DESC,
        (CASE WHEN @sortColumn = 'DocumentTypeId' AND @sortOrder = 'asc' THEN org.DocumentTypeId END) ASC,
        (CASE WHEN @sortColumn = 'DocumentTypeId' AND @sortOrder = 'desc' THEN org.DocumentTypeId END) DESC,
        (CASE WHEN @sortColumn = 'CreatedOn' AND @sortOrder = 'asc' THEN org.CreatedOn END) ASC,
        (CASE WHEN @sortColumn = 'CreatedOn' AND @sortOrder = 'desc' THEN org.CreatedOn END) DESC,
        (CASE WHEN @sortColumn = 'LastModifiedOn' THEN org.LastModifiedOn END) DESC
    OFFSET @pageSize * (@pageNumber - 1) ROWS
    FETCH NEXT @pageSize ROWS ONLY;
END