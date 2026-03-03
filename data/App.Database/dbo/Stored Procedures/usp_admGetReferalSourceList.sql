/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetReferalSourceList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'ReferalSourceName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ReferalSourceID]
        , t.[ReferalSourceName]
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
    FROM [mst].[MasterReferalSource] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ReferalSourceID] LIKE '%' + @SearchText + '%'
                    OR t.[ReferalSourceName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ReferalSourceID'
                    AND @SortOrder = 'ASC'
                    THEN t.[ReferalSourceID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ReferalSourceID'
                    AND @SortOrder = 'DESC'
                    THEN t.[ReferalSourceID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ReferalSourceName'
                    AND @SortOrder = 'ASC'
                    THEN t.[ReferalSourceName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ReferalSourceName'
                    AND @SortOrder = 'DESC'
                    THEN t.[ReferalSourceName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END