CREATE PROCEDURE [dbo].[usp_admGetDocumentTypeById] (@DocumentTypeID INT = 0)
AS
BEGIN
    SELECT t.[DocumentTypeID]
        , t.[DocumentName]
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
    FROM [mst].[MasterDocumentType] t
    WHERE t.[DocumentTypeID] = @DocumentTypeID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END