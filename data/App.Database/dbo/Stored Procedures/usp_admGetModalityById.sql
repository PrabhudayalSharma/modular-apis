CREATE PROCEDURE [dbo].[usp_admGetModalityById] (@MasterModalityId INT = 0)
AS
BEGIN
    SELECT t.[MasterModalityId]
        , t.[Name]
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
    FROM [prog].[MasterModality] t
    WHERE t.[MasterModalityId] = @MasterModalityId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END