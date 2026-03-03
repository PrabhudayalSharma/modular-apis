/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetSuffixList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'SuffixName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[SuffixId]
        , t.[SuffixName]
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
    FROM [mst].[MasterSuffix] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[SuffixId] LIKE '%' + @SearchText + '%'
                    OR t.[SuffixName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'SuffixId'
                    AND @SortOrder = 'ASC'
                    THEN t.[SuffixId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SuffixId'
                    AND @SortOrder = 'DESC'
                    THEN t.[SuffixId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'SuffixName'
                    AND @SortOrder = 'ASC'
                    THEN t.[SuffixName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SuffixName'
                    AND @SortOrder = 'DESC'
                    THEN t.[SuffixName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END