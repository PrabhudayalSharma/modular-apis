CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionTokensById] (@SessionTokenId INT = 0)
AS
BEGIN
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
    FROM [cms].[GroupSessionTokens] t
    WHERE t.[SessionTokenId] = @SessionTokenId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END