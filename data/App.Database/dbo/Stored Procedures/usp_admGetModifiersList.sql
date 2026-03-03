/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetModifiersList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'ModifierName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ModifierId]
        , t.[ModifierName]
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
    FROM [mst].[MasterModifiers] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ModifierId] LIKE '%' + @SearchText + '%'
                    OR t.[ModifierName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ModifierId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ModifierId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ModifierId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ModifierId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ModifierName'
                    AND @SortOrder = 'ASC'
                    THEN t.[ModifierName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ModifierName'
                    AND @SortOrder = 'DESC'
                    THEN t.[ModifierName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END