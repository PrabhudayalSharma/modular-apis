/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetLocationsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'LocationName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[LocationID]
        , t.[LocationName]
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
    FROM [mst].[MasterLocations] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[LocationID] LIKE '%' + @SearchText + '%'
                    OR t.[LocationName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'LocationID'
                    AND @SortOrder = 'ASC'
                    THEN t.[LocationID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'LocationID'
                    AND @SortOrder = 'DESC'
                    THEN t.[LocationID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'LocationName'
                    AND @SortOrder = 'ASC'
                    THEN t.[LocationName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'LocationName'
                    AND @SortOrder = 'DESC'
                    THEN t.[LocationName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END