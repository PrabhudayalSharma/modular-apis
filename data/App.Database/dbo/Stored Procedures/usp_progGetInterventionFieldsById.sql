CREATE PROCEDURE [dbo].[usp_progGetInterventionFieldsById] (@InterventionFieldId INT = 0)
AS
BEGIN
    SELECT t.[InterventionFieldId]
        , t.[FieldName]
        , t.[FieldCode]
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
    FROM [prog].[InterventionFields] t
    WHERE t.[InterventionFieldId] = @InterventionFieldId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END