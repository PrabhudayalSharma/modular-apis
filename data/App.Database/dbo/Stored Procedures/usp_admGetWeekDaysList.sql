/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetWeekDaysList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'WeekDayName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[MasterWeekDaysId]
        , t.[WeekDayName]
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
    FROM [mst].[MasterWeekDays] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[MasterWeekDaysId] LIKE '%' + @SearchText + '%'
                    OR t.[WeekDayName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'MasterWeekDaysId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MasterWeekDaysId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MasterWeekDaysId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MasterWeekDaysId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'WeekDayName'
                    AND @SortOrder = 'ASC'
                    THEN t.[WeekDayName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'WeekDayName'
                    AND @SortOrder = 'DESC'
                    THEN t.[WeekDayName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END