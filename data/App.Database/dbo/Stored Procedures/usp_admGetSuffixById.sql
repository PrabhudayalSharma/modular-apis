CREATE PROCEDURE [dbo].[usp_admGetSuffixById] (@SuffixId INT = 0)
AS
BEGIN
    SELECT t.[SuffixId]
        , t.[SuffixName]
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
    FROM [mst].[MasterSuffix] t
    WHERE t.[SuffixId] = @SuffixId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END