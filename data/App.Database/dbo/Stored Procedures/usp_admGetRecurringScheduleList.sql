/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetRecurringScheduleList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'RecurringScheduleName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[RecurringScheduleId]
        , t.[RecurringScheduleName]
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
    FROM [mst].[MasterRecurringSchedule] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[RecurringScheduleId] LIKE '%' + @SearchText + '%'
                    OR t.[RecurringScheduleName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'RecurringScheduleId'
                    AND @SortOrder = 'ASC'
                    THEN t.[RecurringScheduleId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RecurringScheduleId'
                    AND @SortOrder = 'DESC'
                    THEN t.[RecurringScheduleId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'RecurringScheduleName'
                    AND @SortOrder = 'ASC'
                    THEN t.[RecurringScheduleName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RecurringScheduleName'
                    AND @SortOrder = 'DESC'
                    THEN t.[RecurringScheduleName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END