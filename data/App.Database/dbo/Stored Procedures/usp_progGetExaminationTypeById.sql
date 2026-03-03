CREATE PROCEDURE [dbo].[usp_progGetExaminationTypeById] (@ExaminationTypeId INT = 0)
AS
BEGIN
    SELECT t.[ExaminationTypeId]
        , t.[MentalStatusExaminationId]
        , t.[MentalTypeName]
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
    FROM [prog].[ExaminationType] t
    WHERE t.[ExaminationTypeId] = @ExaminationTypeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END