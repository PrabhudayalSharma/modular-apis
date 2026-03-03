CREATE PROCEDURE [dbo].[usp_admGetEthinicityById] (@EthinicityId INT = 0)
AS
BEGIN
    SELECT t.[EthinicityId]
        , t.[EthinicityName]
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
    FROM [mst].[MasterEthinicity] t
    WHERE t.[EthinicityId] = @EthinicityId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END