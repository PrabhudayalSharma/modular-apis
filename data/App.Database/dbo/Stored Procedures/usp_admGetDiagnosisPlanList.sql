/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDiagnosisPlanList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DiagnosisPlanName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[DiagnosisPlanId]
        , t.[DiagnosisPlanName]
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
    FROM [prog].[MasterDiagnosisPlan] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[DiagnosisPlanId] LIKE '%' + @SearchText + '%'
                    OR t.[DiagnosisPlanName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'DiagnosisPlanId'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisPlanId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisPlanId'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisPlanId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisPlanName'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisPlanName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisPlanName'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisPlanName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END