/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetLabsTestTypeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'TestTypeName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[TestTypeId]
        , t.[TestTypeName]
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
    FROM [prog].[MasterLabsTestType] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[TestTypeId] LIKE '%' + @SearchText + '%'
                    OR t.[TestTypeName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'TestTypeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[TestTypeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TestTypeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[TestTypeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'TestTypeName'
                    AND @SortOrder = 'ASC'
                    THEN t.[TestTypeName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TestTypeName'
                    AND @SortOrder = 'DESC'
                    THEN t.[TestTypeName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END