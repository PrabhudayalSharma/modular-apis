/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetGenderExpressionList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'GenderExpressionName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[GenderExpressionId]
        , t.[GenderExpressionName]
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
    FROM [mst].[MasterGenderExpression] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[GenderExpressionId] LIKE '%' + @SearchText + '%'
                    OR t.[GenderExpressionName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'GenderExpressionId'
                    AND @SortOrder = 'ASC'
                    THEN t.[GenderExpressionId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'GenderExpressionId'
                    AND @SortOrder = 'DESC'
                    THEN t.[GenderExpressionId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'GenderExpressionName'
                    AND @SortOrder = 'ASC'
                    THEN t.[GenderExpressionName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'GenderExpressionName'
                    AND @SortOrder = 'DESC'
                    THEN t.[GenderExpressionName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END