/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDegreeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DegreeName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[MasterDegreeId]
        , t.[DegreeName]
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
    FROM [mst].[MasterDegree] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[MasterDegreeId] LIKE '%' + @SearchText + '%'
                    OR t.[DegreeName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'MasterDegreeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MasterDegreeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MasterDegreeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MasterDegreeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DegreeName'
                    AND @SortOrder = 'ASC'
                    THEN t.[DegreeName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DegreeName'
                    AND @SortOrder = 'DESC'
                    THEN t.[DegreeName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END