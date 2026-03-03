/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetMaritalStatusList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'MaritalStatusName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[MaritalStatusId]
        , t.[MaritalStatusName]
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
    FROM [mst].[MasterMaritalStatus] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[MaritalStatusId] LIKE '%' + @SearchText + '%'
                    OR t.[MaritalStatusName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'MaritalStatusId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MaritalStatusId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MaritalStatusId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MaritalStatusId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'MaritalStatusName'
                    AND @SortOrder = 'ASC'
                    THEN t.[MaritalStatusName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MaritalStatusName'
                    AND @SortOrder = 'DESC'
                    THEN t.[MaritalStatusName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END