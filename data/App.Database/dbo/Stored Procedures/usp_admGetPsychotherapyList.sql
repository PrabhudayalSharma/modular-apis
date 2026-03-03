/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetPsychotherapyList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'Name');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[MasterPsychotherapyId]
        , t.[Name]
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
    FROM [prog].[MasterPsychotherapy] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[MasterPsychotherapyId] LIKE '%' + @SearchText + '%'
                    OR t.[Name] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'MasterPsychotherapyId'
                    AND @SortOrder = 'ASC'
                    THEN t.[MasterPsychotherapyId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'MasterPsychotherapyId'
                    AND @SortOrder = 'DESC'
                    THEN t.[MasterPsychotherapyId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'Name'
                    AND @SortOrder = 'ASC'
                    THEN t.[Name]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'Name'
                    AND @SortOrder = 'DESC'
                    THEN t.[Name]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END