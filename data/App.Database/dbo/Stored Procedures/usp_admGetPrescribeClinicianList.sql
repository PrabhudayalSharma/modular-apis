/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetPrescribeClinicianList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'PrescribeClinicionName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[PrescribeClinicionID]
        , t.[PrescribeClinicionName]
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
    FROM [mst].[MasterPrescribeClinician] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[PrescribeClinicionID] LIKE '%' + @SearchText + '%'
                    OR t.[PrescribeClinicionName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'PrescribeClinicionID'
                    AND @SortOrder = 'ASC'
                    THEN t.[PrescribeClinicionID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PrescribeClinicionID'
                    AND @SortOrder = 'DESC'
                    THEN t.[PrescribeClinicionID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'PrescribeClinicionName'
                    AND @SortOrder = 'ASC'
                    THEN t.[PrescribeClinicionName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PrescribeClinicionName'
                    AND @SortOrder = 'DESC'
                    THEN t.[PrescribeClinicionName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END