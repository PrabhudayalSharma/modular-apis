CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionTokensList] (
    @PageNumber INT = 1
    , @PageSize INT = 10
    , @SortColumn VARCHAR(50) = ''
    , @SortOrder VARCHAR(5) = ''
    , @SearchText VARCHAR(5) = ''
    )
AS
BEGIN
    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'SessionId');
    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

    SELECT t.[SessionTokenId]
        , t.[SessionId]
        , t.[SessionInvitationId]
        , t.[TokenKey]
        , t.[TokenExpiry]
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
    FROM [cms].[GroupSessionTokens] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[SessionTokenId] LIKE '%' + @SearchText + '%'
                    OR t.[SessionId] LIKE '%' + @SearchText + '%'
                    OR t.[SessionInvitationId] LIKE '%' + @SearchText + '%'
                    OR t.[TokenKey] LIKE '%' + @SearchText + '%'
                    OR t.[TokenExpiry] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
            CASE 
                WHEN @SortColumn = 'SessionTokenId'
                    AND @SortOrder = 'ASC'
                    THEN t.[SessionTokenId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SessionTokenId'
                    AND @SortOrder = 'DESC'
                    THEN t.[SessionTokenId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'SessionId'
                    AND @SortOrder = 'ASC'
                    THEN t.[SessionId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SessionId'
                    AND @SortOrder = 'DESC'
                    THEN t.[SessionId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'SessionInvitationId'
                    AND @SortOrder = 'ASC'
                    THEN t.[SessionInvitationId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'SessionInvitationId'
                    AND @SortOrder = 'DESC'
                    THEN t.[SessionInvitationId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'TokenKey'
                    AND @SortOrder = 'ASC'
                    THEN t.[TokenKey]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TokenKey'
                    AND @SortOrder = 'DESC'
                    THEN t.[TokenKey]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'TokenExpiry'
                    AND @SortOrder = 'ASC'
                    THEN t.[TokenExpiry]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'TokenExpiry'
                    AND @SortOrder = 'DESC'
                    THEN t.[TokenExpiry]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END