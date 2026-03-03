CREATE PROCEDURE [dbo].[usp_admGetClaimStatusById] (@MasterClaimStatusId INT = 0)
AS
BEGIN
    SELECT t.[MasterClaimStatusId]
        , t.[StatusName]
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
    FROM [mst].[MasterClaimStatus] t
    WHERE t.[MasterClaimStatusId] = @MasterClaimStatusId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END