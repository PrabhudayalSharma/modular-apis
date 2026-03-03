CREATE PROCEDURE [dbo].[usp_progGetReviewOfSystemsFieldsById] (@ReviewOfSystemsFieldsId INT = 0)
AS
BEGIN
    SELECT t.[ReviewOfSystemsFieldsId]
        , t.[FieldCode]
        , t.[FieldName]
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
    FROM [prog].[ReviewOfSystemsFields] t
    WHERE t.[ReviewOfSystemsFieldsId] = @ReviewOfSystemsFieldsId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END