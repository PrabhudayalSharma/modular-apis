CREATE PROCEDURE [dbo].[usp_admGetLocationsById] (@LocationID INT = 0)
AS
BEGIN
    SELECT t.[LocationID]
        , t.[LocationName]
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
    FROM [mst].[MasterLocations] t
    WHERE t.[LocationID] = @LocationID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END