/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetDiagnosisStatusList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'DiagnosisStatusName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[DiagnosisStatusId]
        , t.[DiagnosisStatusName]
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
    FROM [prog].[MasterDiagnosisStatus] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[DiagnosisStatusId] LIKE '%' + @SearchText + '%'
                    OR t.[DiagnosisStatusName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'DiagnosisStatusId'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisStatusId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisStatusId'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisStatusId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisStatusName'
                    AND @SortOrder = 'ASC'
                    THEN t.[DiagnosisStatusName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'DiagnosisStatusName'
                    AND @SortOrder = 'DESC'
                    THEN t.[DiagnosisStatusName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END