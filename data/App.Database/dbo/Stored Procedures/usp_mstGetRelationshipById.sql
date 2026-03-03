CREATE PROCEDURE [dbo].[usp_mstGetRelationshipById] (@RelationshipID INT = 0)
AS
BEGIN
    SELECT t.[RelationshipID]
        , t.[RelationshipName]
        , t.[RelationshipType]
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
    FROM [mst].[MasterRelationship] t
    WHERE t.[RelationshipID] = @RelationshipID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END