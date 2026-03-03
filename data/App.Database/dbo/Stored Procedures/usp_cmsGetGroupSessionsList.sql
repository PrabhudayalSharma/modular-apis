CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'SessionKey');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[SessionId]
        , t.[SessionKey]
        , t.[StartTime]
        , t.[EndTime]
        , t.[OrganizationId]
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
    FROM [cms].[GroupSessions] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[SessionId] LIKE '%' + @SearchText + '%'
                    OR t.[SessionKey] LIKE '%' + @SearchText + '%'
                    OR t.[StartTime] LIKE '%' + @SearchText + '%'
                    OR t.[EndTime] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'SessionId'
                    AND @SortOrder = 'ASC'
                    THEN t.[SessionId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SessionId'
                    AND @SortOrder = 'DESC'
                    THEN t.[SessionId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'SessionKey'
                    AND @SortOrder = 'ASC'
                    THEN t.[SessionKey]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SessionKey'
                    AND @SortOrder = 'DESC'
                    THEN t.[SessionKey]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'StartTime'
                    AND @SortOrder = 'ASC'
                    THEN t.[StartTime]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'StartTime'
                    AND @SortOrder = 'DESC'
                    THEN t.[StartTime]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'EndTime'
                    AND @SortOrder = 'ASC'
                    THEN t.[EndTime]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'EndTime'
                    AND @SortOrder = 'DESC'
                    THEN t.[EndTime]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END