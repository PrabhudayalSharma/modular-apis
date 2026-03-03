/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admGetTerminationReasonList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'TerminationReasonName');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[TerminationReasonId]
        , t.[TerminationReasonName]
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
    FROM [prog].[MasterTerminationReason] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[TerminationReasonId] LIKE '%' + @SearchText + '%'
                    OR t.[TerminationReasonName] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'TerminationReasonId'
                    AND @SortOrder = 'ASC'
                    THEN t.[TerminationReasonId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TerminationReasonId'
                    AND @SortOrder = 'DESC'
                    THEN t.[TerminationReasonId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'TerminationReasonName'
                    AND @SortOrder = 'ASC'
                    THEN t.[TerminationReasonName]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TerminationReasonName'
                    AND @SortOrder = 'DESC'
                    THEN t.[TerminationReasonName]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END