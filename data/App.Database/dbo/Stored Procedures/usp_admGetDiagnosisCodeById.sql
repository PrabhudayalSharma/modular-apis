CREATE PROCEDURE [dbo].[usp_admGetDiagnosisCodeById] (@DiagnosisCodeId INT = 0)
AS
BEGIN
    SELECT t.[DiagnosisCodeId]
        , t.[DiagnosisCode]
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
    FROM [mst].[MasterDiagnosisCode] t
    WHERE t.[DiagnosisCodeId] = @DiagnosisCodeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END