CREATE PROCEDURE [dbo].[usp_admGetDiagnosisPlanById] (@DiagnosisPlanId INT = 0)
AS
BEGIN
    SELECT t.[DiagnosisPlanId]
        , t.[DiagnosisPlanName]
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
    FROM [prog].[MasterDiagnosisPlan] t
    WHERE t.[DiagnosisPlanId] = @DiagnosisPlanId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END