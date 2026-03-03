/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetRaceList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'RaceName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[RaceId]
        , t.[RaceName]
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
    FROM [mst].[MasterRace] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[RaceId] LIKE '%' + @SearchText + '%'
                    OR t.[RaceName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'RaceId'
                    AND @SortOrder = 'ASC'
                    THEN t.[RaceId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RaceId'
                    AND @SortOrder = 'DESC'
                    THEN t.[RaceId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'RaceName'
                    AND @SortOrder = 'ASC'
                    THEN t.[RaceName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RaceName'
                    AND @SortOrder = 'DESC'
                    THEN t.[RaceName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END