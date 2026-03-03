
CREATE PROCEDURE pat_CheckProviderAvailability
    @OrgMemberId INT,
    @TimeZone VARCHAR(10),
    @StartDateTime datetime2
AS
BEGIN

DECLARE @starttime DATETIME2
set @StartDateTime= dbo.udf_GetUtcDateTimeByTimezone(@StartDateTime,@timezone);

    SELECT * 
    FROM pat.ClientAppointments
    WHERE OrgMemberId = @OrgMemberId
      AND StartTime <= @StartDateTime
      AND EndTime > @StartDateTime;
END;