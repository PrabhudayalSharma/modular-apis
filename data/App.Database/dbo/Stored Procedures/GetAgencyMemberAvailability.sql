
CREATE PROCEDURE GetAgencyMemberAvailability
    @OrgMemberId INT,
    @LocationId INT
AS
BEGIN
    -- Select filtered and transformed data
    SELECT 
        Usr.OrgMemberAvailabilityId,
        Usr.OrgMemberUserId,
        Usr.DayId,
        -- Assuming StartTime and EndTime are stored as DATETIME or similar
        -- Converting UTC to a specific time zone
        Usr.StartTime,
		Usr.EndTime,
        Usr.Date,
        Usr.isAvailable,
        Usr.LocationId,
        Usr.ReasonId,
        Usr.Duration
    FROM 
       org.orgMemberAvailability Usr
    WHERE 
        Usr.OrgMemberUserId = @OrgMemberId
        AND Usr.isAvailable = 1
        AND Usr.IsDeleted = 0
        AND Usr.LocationId = @LocationId
END