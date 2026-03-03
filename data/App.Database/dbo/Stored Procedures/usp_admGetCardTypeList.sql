/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetCardTypeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'CardTypeName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[CardTypeId]
        , t.[CardTypeName]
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
    FROM [mst].[MasterCardType] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[CardTypeId] LIKE '%' + @SearchText + '%'
                    OR t.[CardTypeName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'CardTypeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[CardTypeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'CardTypeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[CardTypeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'CardTypeName'
                    AND @SortOrder = 'ASC'
                    THEN t.[CardTypeName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'CardTypeName'
                    AND @SortOrder = 'DESC'
                    THEN t.[CardTypeName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END