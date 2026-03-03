CREATE PROCEDURE [dbo].[usp_progGetExaminationTypeList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'MentalStatusExaminationId');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[ExaminationTypeId]
        , t.[MentalStatusExaminationId]
        , t.[MentalTypeName]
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
    FROM [prog].[ExaminationType] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[ExaminationTypeId] LIKE '%' + @SearchText + '%'
                    OR t.[MentalStatusExaminationId] LIKE '%' + @SearchText + '%'
                    OR t.[MentalTypeName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'ExaminationTypeId'
                    AND @SortOrder = 'ASC'
                    THEN t.[ExaminationTypeId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'ExaminationTypeId'
                    AND @SortOrder = 'DESC'
                    THEN t.[ExaminationTypeId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'MentalStatusExaminationId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MentalStatusExaminationId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MentalStatusExaminationId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MentalStatusExaminationId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'MentalTypeName'
                    AND @SortOrder = 'ASC'
                    THEN t.[MentalTypeName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MentalTypeName'
                    AND @SortOrder = 'DESC'
                    THEN t.[MentalTypeName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END