CREATE PROCEDURE [dbo].[usp_cmsGetGroupSessionsById] (@SessionId INT = 0)
AS
BEGIN
    SELECT t.[SessionId]
        , t.[SessionKey]
        , t.[StartTime]
        , t.[EndTime]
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
    FROM [cms].[GroupSessions] t
    WHERE t.[SessionId] = @SessionId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END