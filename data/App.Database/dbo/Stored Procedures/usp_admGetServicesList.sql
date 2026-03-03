/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetServicesList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'ServiceName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ServiceId]
        , t.[ServiceName]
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
    FROM [mst].[MasterServices] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ServiceId] LIKE '%' + @SearchText + '%'
                    OR t.[ServiceName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ServiceId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ServiceId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ServiceId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ServiceId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ServiceName'
                    AND @SortOrder = 'ASC'
                    THEN t.[ServiceName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ServiceName'
                    AND @SortOrder = 'DESC'
                    THEN t.[ServiceName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END