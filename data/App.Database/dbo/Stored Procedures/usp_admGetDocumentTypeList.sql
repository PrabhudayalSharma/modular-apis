/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDocumentTypeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DocumentName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[DocumentTypeID]
        , t.[DocumentName]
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
    FROM [mst].[MasterDocumentType] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[DocumentTypeID] LIKE '%' + @SearchText + '%'
                    OR t.[DocumentName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'DocumentTypeID'
                    AND @SortOrder = 'ASC'
                    THEN t.[DocumentTypeID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DocumentTypeID'
                    AND @SortOrder = 'DESC'
                    THEN t.[DocumentTypeID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DocumentName'
                    AND @SortOrder = 'ASC'
                    THEN t.[DocumentName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DocumentName'
                    AND @SortOrder = 'DESC'
                    THEN t.[DocumentName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END