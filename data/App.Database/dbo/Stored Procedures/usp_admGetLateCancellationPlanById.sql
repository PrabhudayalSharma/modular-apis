CREATE PROCEDURE [dbo].[usp_admGetLateCancellationPlanById] (@PlanId INT = 0)
AS
BEGIN
    SELECT t.[PlanId]
        , t.[PlanName]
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
    FROM [prog].[MasterLateCancellationPlan] t
    WHERE t.[PlanId] = @PlanId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END