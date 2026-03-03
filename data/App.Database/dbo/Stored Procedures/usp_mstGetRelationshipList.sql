CREATE PROCEDURE [dbo].[usp_mstGetRelationshipList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'RelationshipName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[RelationshipID]
        , t.[RelationshipName]
        , t.[RelationshipType]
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
    FROM [mst].[MasterRelationship] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[RelationshipID] LIKE '%' + @SearchText + '%'
                    OR t.[RelationshipName] LIKE '%' + @SearchText + '%'
                    OR t.[RelationshipType] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'RelationshipID'
                    AND @SortOrder = 'ASC'
                    THEN t.[RelationshipID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RelationshipID'
                    AND @SortOrder = 'DESC'
                    THEN t.[RelationshipID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'RelationshipName'
                    AND @SortOrder = 'ASC'
                    THEN t.[RelationshipName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RelationshipName'
                    AND @SortOrder = 'DESC'
                    THEN t.[RelationshipName]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'RelationshipType'
                    AND @SortOrder = 'ASC'
                    THEN t.[RelationshipType]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'RelationshipType'
                    AND @SortOrder = 'DESC'
                    THEN t.[RelationshipType]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END