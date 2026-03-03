CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionInvitationsList] (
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

    SELECT t.[SessionInvitationId]
        , t.[SessionId]
        , t.[AppointmentId]
        , t.[UserId]
        , t.[InvitaionId]
        , t.[OrganizationId]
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
    FROM [cms].[GroupSessionInvitations] t
    WHERE ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
        AND (
            @SearchText = ''
            OR (
                @SearchText <> ''
                AND (
                    t.[SessionInvitationId] LIKE '%' + @SearchText + '%'
                    OR t.[SessionId] LIKE '%' + @SearchText + '%'
                    OR t.[AppointmentId] LIKE '%' + @SearchText + '%'
                    OR t.[UserId] LIKE '%' + @SearchText + '%'
                    OR t.[InvitaionId] LIKE '%' + @SearchText + '%'
                    )
                )
            )
    ORDER BY (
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
                WHEN @SortColumn = 'AppointmentId'
                    AND @SortOrder = 'ASC'
                    THEN t.[AppointmentId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'AppointmentId'
                    AND @SortOrder = 'DESC'
                    THEN t.[AppointmentId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'UserId'
                    AND @SortOrder = 'ASC'
                    THEN t.[UserId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'UserId'
                    AND @SortOrder = 'DESC'
                    THEN t.[UserId]
                END
            ) DESC
        , (
            CASE 
                WHEN @SortColumn = 'InvitaionId'
                    AND @SortOrder = 'ASC'
                    THEN t.[InvitaionId]
                END
            ) ASC
        , (
            CASE 
                WHEN @SortColumn = 'InvitaionId'
                    AND @SortOrder = 'DESC'
                    THEN t.[InvitaionId]
                END
            ) DESC OFFSET @PageSize * (@PageNumber - 1) ROWS

    FETCH NEXT @PageSize ROWS ONLY;
END