/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetPronounsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'PronounsName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[PronounsId]
        , t.[PronounsName]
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
    FROM [mst].[MasterPronouns] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[PronounsId] LIKE '%' + @SearchText + '%'
                    OR t.[PronounsName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'PronounsId'
                    AND @SortOrder = 'ASC'
                    THEN t.[PronounsId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PronounsId'
                    AND @SortOrder = 'DESC'
                    THEN t.[PronounsId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'PronounsName'
                    AND @SortOrder = 'ASC'
                    THEN t.[PronounsName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PronounsName'
                    AND @SortOrder = 'DESC'
                    THEN t.[PronounsName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END