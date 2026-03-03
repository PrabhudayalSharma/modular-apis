CREATE PROCEDURE [dbo].[usp_admGetWeekDaysById] (@MasterWeekDaysId INT = 0)
AS
BEGIN
    SELECT t.[MasterWeekDaysId]
        , t.[WeekDayName]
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
    FROM [mst].[MasterWeekDays] t
    WHERE t.[MasterWeekDaysId] = @MasterWeekDaysId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END