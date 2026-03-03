/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDiagnosisCodeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DiagnosisCode');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[DiagnosisCodeId]
        , t.[DiagnosisCode]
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
    FROM [mst].[MasterDiagnosisCode] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[DiagnosisCodeId] LIKE '%' + @SearchText + '%'
                    OR t.[DiagnosisCode] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'DiagnosisCodeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisCodeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisCodeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisCodeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisCode'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisCode]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisCode'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisCode]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END