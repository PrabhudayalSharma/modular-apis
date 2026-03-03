CREATE PROCEDURE [dbo].[usp_mstGetICDCodeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'ICDCode');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ICDCodeId]
        , t.[ICDCode]
        , t.[ICDCodeDesc]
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
    FROM [mst].[MasterICDCode] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ICDCodeId] LIKE '%' + @SearchText + '%'
                    OR t.[ICDCode] LIKE '%' + @SearchText + '%'
                    OR t.[ICDCodeDesc] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ICDCodeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ICDCodeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ICDCodeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ICDCodeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ICDCode'
                    AND @SortOrder = 'ASC'
                    THEN t.[ICDCode]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ICDCode'
                    AND @SortOrder = 'DESC'
                    THEN t.[ICDCode]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'ICDCodeDesc'
                    AND @SortOrder = 'ASC'
                    THEN t.[ICDCodeDesc]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ICDCodeDesc'
                    AND @SortOrder = 'DESC'
                    THEN t.[ICDCodeDesc]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END