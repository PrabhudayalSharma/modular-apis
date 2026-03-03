CREATE PROCEDURE [dbo].[usp_admGetDiagnosisStatusById] (@DiagnosisStatusId INT = 0)
AS
BEGIN
    SELECT t.[DiagnosisStatusId]
        , t.[DiagnosisStatusName]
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
    FROM [prog].[MasterDiagnosisStatus] t
    WHERE t.[DiagnosisStatusId] = @DiagnosisStatusId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END