CREATE PROCEDURE [dbo].[usp_admGetReferalSourceById] (@ReferalSourceID INT = 0)
AS
BEGIN
    SELECT t.[ReferalSourceID]
        , t.[ReferalSourceName]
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
    FROM [mst].[MasterReferalSource] t
    WHERE t.[ReferalSourceID] = @ReferalSourceID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END