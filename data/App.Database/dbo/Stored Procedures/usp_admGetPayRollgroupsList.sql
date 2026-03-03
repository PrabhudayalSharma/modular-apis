/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetPayRollgroupsList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'PayRollGroupName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[PayRollGroupID]
        , t.[PayRollGroupName]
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
    FROM [mst].[MasterPayRollgroups] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[PayRollGroupID] LIKE '%' + @SearchText + '%'
                    OR t.[PayRollGroupName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'PayRollGroupID'
                    AND @SortOrder = 'ASC'
                    THEN t.[PayRollGroupID]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PayRollGroupID'
                    AND @SortOrder = 'DESC'
                    THEN t.[PayRollGroupID]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'PayRollGroupName'
                    AND @SortOrder = 'ASC'
                    THEN t.[PayRollGroupName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'PayRollGroupName'
                    AND @SortOrder = 'DESC'
                    THEN t.[PayRollGroupName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END