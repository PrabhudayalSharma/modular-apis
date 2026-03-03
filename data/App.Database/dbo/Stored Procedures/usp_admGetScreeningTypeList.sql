/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetScreeningTypeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'type_name');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[id]
        , t.[type_name]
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
    FROM [mst].[MasterScreeningType] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[id] LIKE '%' + @SearchText + '%'
                    OR t.[type_name] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'id'
                    AND @SortOrder = 'ASC'
                    THEN t.[id]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'id'
                    AND @SortOrder = 'DESC'
                    THEN t.[id]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'type_name'
                    AND @SortOrder = 'ASC'
                    THEN t.[type_name]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'type_name'
                    AND @SortOrder = 'DESC'
                    THEN t.[type_name]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END