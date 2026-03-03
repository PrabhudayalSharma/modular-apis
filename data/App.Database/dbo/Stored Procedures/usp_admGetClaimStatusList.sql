/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetClaimStatusList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'StatusName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[MasterClaimStatusId]
        , t.[StatusName]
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
    FROM [mst].[MasterClaimStatus] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[MasterClaimStatusId] LIKE '%' + @SearchText + '%'
                    OR t.[StatusName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'MasterClaimStatusId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MasterClaimStatusId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MasterClaimStatusId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MasterClaimStatusId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'StatusName'
                    AND @SortOrder = 'ASC'
                    THEN t.[StatusName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'StatusName'
                    AND @SortOrder = 'DESC'
                    THEN t.[StatusName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END