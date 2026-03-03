CREATE PROCEDURE [dbo].[usp_progGetReviewOfSystemsFieldsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'FieldCode');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ReviewOfSystemsFieldsId]
        , t.[FieldCode]
        , t.[FieldName]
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
    FROM [prog].[ReviewOfSystemsFields] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ReviewOfSystemsFieldsId] LIKE '%' + @SearchText + '%'
                    OR t.[FieldCode] LIKE '%' + @SearchText + '%'
                    OR t.[FieldName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ReviewOfSystemsFieldsId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ReviewOfSystemsFieldsId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ReviewOfSystemsFieldsId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ReviewOfSystemsFieldsId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'FieldCode'
                    AND @SortOrder = 'ASC'
                    THEN t.[FieldCode]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'FieldCode'
                    AND @SortOrder = 'DESC'
                    THEN t.[FieldCode]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'FieldName'
                    AND @SortOrder = 'ASC'
                    THEN t.[FieldName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'FieldName'
                    AND @SortOrder = 'DESC'
                    THEN t.[FieldName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END