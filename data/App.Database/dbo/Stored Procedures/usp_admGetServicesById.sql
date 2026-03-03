CREATE PROCEDURE [dbo].[usp_admGetServicesById] (@ServiceId INT = 0)
AS
BEGIN
    SELECT t.[ServiceId]
        , t.[ServiceName]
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
    FROM [mst].[MasterServices] t
    WHERE t.[ServiceId] = @ServiceId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END