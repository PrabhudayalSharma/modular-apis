CREATE PROCEDURE [dbo].[usp_admGetMentalStatusExaminationById] (@MentalStatusExaminationId INT = 0)
AS
BEGIN
    SELECT t.[MentalStatusExaminationId]
        , t.[TypeName]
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
    FROM [prog].[MentalStatusExamination] t
    WHERE t.[MentalStatusExaminationId] = @MentalStatusExaminationId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END