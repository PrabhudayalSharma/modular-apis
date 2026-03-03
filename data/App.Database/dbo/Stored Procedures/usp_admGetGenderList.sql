/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetGenderList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'GenderName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[GenderId]
        , t.[GenderName]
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
    FROM [mst].[MasterGender] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[GenderId] LIKE '%' + @SearchText + '%'
                    OR t.[GenderName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'GenderId'
                    AND @SortOrder = 'ASC'
                    THEN t.[GenderId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'GenderId'
                    AND @SortOrder = 'DESC'
                    THEN t.[GenderId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'GenderName'
                    AND @SortOrder = 'ASC'
                    THEN t.[GenderName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'GenderName'
                    AND @SortOrder = 'DESC'
                    THEN t.[GenderName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END