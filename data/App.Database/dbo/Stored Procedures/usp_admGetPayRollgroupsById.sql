CREATE PROCEDURE [dbo].[usp_admGetPayRollgroupsById] (@PayRollGroupID INT = 0)
AS
BEGIN
    SELECT t.[PayRollGroupID]
        , t.[PayRollGroupName]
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
    FROM [mst].[MasterPayRollgroups] t
    WHERE t.[PayRollGroupID] = @PayRollGroupID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END