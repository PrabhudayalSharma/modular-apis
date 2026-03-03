CREATE PROCEDURE [dbo].[usp_admGetDiagnosisDiseaseById] (@DiagnosisDiseaseId INT = 0)
AS
BEGIN
    SELECT t.[DiagnosisDiseaseId]
        , t.[DiagnosisDiseaseName]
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
    FROM [prog].[MasterDiagnosisDisease] t
    WHERE t.[DiagnosisDiseaseId] = @DiagnosisDiseaseId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END