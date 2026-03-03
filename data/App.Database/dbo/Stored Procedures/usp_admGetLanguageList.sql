/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetLanguageList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'LanguageName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[LanguageId]
        , t.[LanguageName]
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
    FROM [mst].[MasterLanguage] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[LanguageId] LIKE '%' + @SearchText + '%'
                    OR t.[LanguageName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'LanguageId'
                    AND @SortOrder = 'ASC'
                    THEN t.[LanguageId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'LanguageId'
                    AND @SortOrder = 'DESC'
                    THEN t.[LanguageId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'LanguageName'
                    AND @SortOrder = 'ASC'
                    THEN t.[LanguageName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'LanguageName'
                    AND @SortOrder = 'DESC'
                    THEN t.[LanguageName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END