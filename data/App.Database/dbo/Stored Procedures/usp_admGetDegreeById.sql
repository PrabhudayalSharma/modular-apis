CREATE PROCEDURE [dbo].[usp_admGetDegreeById] (@MasterDegreeId INT = 0)
AS
BEGIN
    SELECT t.[MasterDegreeId]
        , t.[DegreeName]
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
    FROM [mst].[MasterDegree] t
    WHERE t.[MasterDegreeId] = @MasterDegreeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END