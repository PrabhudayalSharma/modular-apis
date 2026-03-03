/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetColorsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'ColorCode');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ColorId]
        , t.[ColorCode]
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
    FROM [mst].[MasterColors] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ColorId] LIKE '%' + @SearchText + '%'
                    OR t.[ColorCode] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ColorId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ColorId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ColorId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ColorId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ColorCode'
                    AND @SortOrder = 'ASC'
                    THEN t.[ColorCode]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ColorCode'
                    AND @SortOrder = 'DESC'
                    THEN t.[ColorCode]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END