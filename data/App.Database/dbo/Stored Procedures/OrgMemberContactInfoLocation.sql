
CREATE PROCEDURE [dbo].[OrgMemberContactInfoLocation]
    @OrgMemberId INT,
    @LocationId INT,
    @TimeZone VARCHAR(10),
    @StartDate datetime2,
    @duration INT = 10
AS
BEGIN
    DECLARE @starttime DATETIME2,
            @endtime DATETIME2,
            @sequencelimit INT = 0;

    SET @StartDate = dbo.udf_GetUtcDateTimeByTimezone(@StartDate, @timezone);

    SELECT 
        @starttime = dbo.udf_DateTimeWithTimezone(
                        DATEADD(dd, DATEDIFF(dd, '1900', @StartDate), CAST(CAST(StartTime AS TIME) AS DATETIME2)), @timezone),
        @endtime = dbo.udf_DateTimeWithTimezone(
                        DATEADD(dd, DATEDIFF(dd, '1900', @StartDate), CAST(CAST(EndTime AS TIME) AS DATETIME2)), @timezone)
    FROM org.orgMemberAvailability AS Usr
    WHERE 
        Usr.OrgMemberUserId = @OrgMemberId
        AND Usr.isAvailable = 1
        AND Usr.LocationId = @LocationId
        AND dayid = DATEPART(dw, @StartDate);

    SELECT 
        @starttime AS AvailabilityStartTime,
        @endtime AS AvailabilityEndTime;

    SET @sequencelimit = DATEDIFF(mi, @starttime, @endtime) + 1;

    SELECT 
        DATEADD(mi, SeriesNo, @starttime) AS SlotStartTime,
        DATEADD(mi, @duration, DATEADD(mi, SeriesNo, @starttime)) AS SlotEndTime
    FROM dbo.Series AS s 
    WHERE 
        SeriesNo % 10 = 0 
        AND SeriesNo < @sequencelimit;
END