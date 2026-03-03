CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionInvitationsById] (@SessionInvitationId INT = 0)
AS
BEGIN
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
    FROM [cms].[GroupSessionInvitations] t
    WHERE t.[SessionInvitationId] = @SessionInvitationId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END