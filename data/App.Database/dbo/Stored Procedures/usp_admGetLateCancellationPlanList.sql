/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetLateCancellationPlanList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'PlanName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[PlanId]
        , t.[PlanName]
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
    FROM [prog].[MasterLateCancellationPlan] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[PlanId] LIKE '%' + @SearchText + '%'
                    OR t.[PlanName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'PlanId'
                    AND @SortOrder = 'ASC'
                    THEN t.[PlanId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PlanId'
                    AND @SortOrder = 'DESC'
                    THEN t.[PlanId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'PlanName'
                    AND @SortOrder = 'ASC'
                    THEN t.[PlanName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PlanName'
                    AND @SortOrder = 'DESC'
                    THEN t.[PlanName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END