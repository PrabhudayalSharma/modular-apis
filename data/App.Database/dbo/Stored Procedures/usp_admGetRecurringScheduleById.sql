CREATE PROCEDURE [dbo].[usp_admGetRecurringScheduleById] (@RecurringScheduleId INT = 0)
AS
BEGIN
    SELECT t.[RecurringScheduleId]
        , t.[RecurringScheduleName]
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
    FROM [mst].[MasterRecurringSchedule] t
    WHERE t.[RecurringScheduleId] = @RecurringScheduleId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END