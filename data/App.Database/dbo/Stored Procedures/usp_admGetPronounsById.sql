CREATE PROCEDURE [dbo].[usp_admGetPronounsById] (@PronounsId INT = 0)
AS
BEGIN
    SELECT t.[PronounsId]
        , t.[PronounsName]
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
    FROM [mst].[MasterPronouns] t
    WHERE t.[PronounsId] = @PronounsId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END