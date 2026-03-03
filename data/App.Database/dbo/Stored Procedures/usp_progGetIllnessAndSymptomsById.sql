CREATE PROCEDURE [dbo].[usp_progGetIllnessAndSymptomsById] (@IllnessAndSymptomsId INT = 0)
AS
BEGIN
    SELECT t.[IllnessAndSymptomsId]
        , t.[IllnessType]
        , t.[Symptoms]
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
    FROM [prog].[MasterIllnessAndSymptoms] t
    WHERE t.[IllnessAndSymptomsId] = @IllnessAndSymptomsId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END