CREATE PROCEDURE [dbo].[usp_admGetRolesList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'RoleName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[RoleId]
        , t.[RoleName]
        , t.[CodeKey]
        , t.[IsSystem]
        , t.[CreatedBy]
        , t.[CreatedOn]
        , t.[CreatedIpAddress]
        , t.[LastModifiedBy]
        , t.[LastModifiedOn]
        , t.[LastModifiedIpAddress]
        , t.[IsActive]
        , t.[IsDeleted]
        , t.[DeletedBy]
        , t.[DeletedOn]
        , t.[DeletedIpAddress]
        , COUNT(CASE 
                WHEN ISNULL(t.[IsActive], 1) = 1
                    AND ISNULL(t.[IsDeleted], 0) = 0
                    THEN 1
                ELSE NULL
                END) OVER () AS [TotalRecords]
    FROM [org].[Roles] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[RoleId] LIKE '%' + @SearchText + '%'
                    OR t.[RoleName] LIKE '%' + @SearchText + '%'
                    OR t.[CodeKey] LIKE '%' + @SearchText + '%'
                    OR t.[IsSystem] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'RoleId'
                    AND @SortOrder = 'ASC'
                    THEN t.[RoleId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RoleId'
                    AND @SortOrder = 'DESC'
                    THEN t.[RoleId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'RoleName'
                    AND @SortOrder = 'ASC'
                    THEN t.[RoleName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RoleName'
                    AND @SortOrder = 'DESC'
                    THEN t.[RoleName]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'CodeKey'
                    AND @SortOrder = 'ASC'
                    THEN t.[CodeKey]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'CodeKey'
                    AND @SortOrder = 'DESC'
                    THEN t.[CodeKey]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'IsSystem'
                    AND @SortOrder = 'ASC'
                    THEN t.[IsSystem]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'IsSystem'
                    AND @SortOrder = 'DESC'
                    THEN t.[IsSystem]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END