/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetCountriesList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'CountryName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[CountryID]
        , t.[CountryName]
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
    FROM [mst].[MasterCountries] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[CountryID] LIKE '%' + @SearchText + '%'
                    OR t.[CountryName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'CountryID'
                    AND @SortOrder = 'ASC'
                    THEN t.[CountryID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'CountryID'
                    AND @SortOrder = 'DESC'
                    THEN t.[CountryID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'CountryName'
                    AND @SortOrder = 'ASC'
                    THEN t.[CountryName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'CountryName'
                    AND @SortOrder = 'DESC'
                    THEN t.[CountryName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END