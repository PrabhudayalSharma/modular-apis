CREATE PROCEDURE [dbo].[usp_progGetIllnessAndSymptomsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'IllnessType');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[IllnessAndSymptomsId]
        , t.[IllnessType]
        , t.[Symptoms]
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
    FROM [prog].[MasterIllnessAndSymptoms] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[IllnessAndSymptomsId] LIKE '%' + @SearchText + '%'
                    OR t.[IllnessType] LIKE '%' + @SearchText + '%'
                    OR t.[Symptoms] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'IllnessAndSymptomsId'
                    AND @SortOrder = 'ASC'
                    THEN t.[IllnessAndSymptomsId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'IllnessAndSymptomsId'
                    AND @SortOrder = 'DESC'
                    THEN t.[IllnessAndSymptomsId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'IllnessType'
                    AND @SortOrder = 'ASC'
                    THEN t.[IllnessType]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'IllnessType'
                    AND @SortOrder = 'DESC'
                    THEN t.[IllnessType]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'Symptoms'
                    AND @SortOrder = 'ASC'
                    THEN t.[Symptoms]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'Symptoms'
                    AND @SortOrder = 'DESC'
                    THEN t.[Symptoms]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END