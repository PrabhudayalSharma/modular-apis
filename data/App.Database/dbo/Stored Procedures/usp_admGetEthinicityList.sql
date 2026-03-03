/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetEthinicityList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'EthinicityName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[EthinicityId]
        , t.[EthinicityName]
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
    FROM [mst].[MasterEthinicity] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[EthinicityId] LIKE '%' + @SearchText + '%'
                    OR t.[EthinicityName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'EthinicityId'
                    AND @SortOrder = 'ASC'
                    THEN t.[EthinicityId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'EthinicityId'
                    AND @SortOrder = 'DESC'
                    THEN t.[EthinicityId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'EthinicityName'
                    AND @SortOrder = 'ASC'
                    THEN t.[EthinicityName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'EthinicityName'
                    AND @SortOrder = 'DESC'
                    THEN t.[EthinicityName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END