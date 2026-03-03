/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDiagnosisDiseaseList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DiagnosisDiseaseName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[DiagnosisDiseaseId]
        , t.[DiagnosisDiseaseName]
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
    FROM [prog].[MasterDiagnosisDisease] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[DiagnosisDiseaseId] LIKE '%' + @SearchText + '%'
                    OR t.[DiagnosisDiseaseName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'DiagnosisDiseaseId'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisDiseaseId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisDiseaseId'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisDiseaseId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisDiseaseName'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisDiseaseName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisDiseaseName'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisDiseaseName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END