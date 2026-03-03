CREATE   PROCEDURE usp_GetOneLastAndOneUpcomingAppointments-- 3,1
    @ClientId INT,
    @OrganizationId INT
AS
BEGIN
    SET NOCOUNT ON; 

    WITH LastAppointment AS (
        SELECT TOP 1
            appt.AppointmentId,
            appt.AppointmentTypeId,
            appt.ClientId,
            appt.StartDate,
            appt.StartTime,
            appt.EndTime,
            appt.Notes,
            appt.OrgMemberId,
            appt.isNonPatient,
            appt.LocationID,
            ISNULL(
                dbo.udf_DecryptText(ci.Guid, ci.FirstName) + ' ' + 
                ISNULL(dbo.udf_DecryptText(ci.Guid, ci.MiddleInitail), '') + ' ' + 
                dbo.udf_DecryptText(ci.Guid, ci.LastName), '') AS PatientName,
            ci.ImageUrl AS PatientProfileImg,
            appt.isRecurring,
            1 AS isLastAppointment,
            0 AS isUpcomingAppointment,
            am.FirstName + ' ' + am.LastName AS StaffName,
            am.ImageUrl AS ProviderProfileImg,
            amc.Role AS RoleId,
            mr.RoleName,
            appt.IsActive,
            appt.ColorID,
            appt.ChooseRoom,
            appt.ModifierId,
            appt.ServiceUnit,
            appt.StatusId,
            appt.Fees,
            appt.RecurringAppointmentId
        FROM pat.ClientAppointments AS appt
        INNER JOIN pat.ClientInfo AS ci ON appt.ClientId = ci.ClientId
        LEFT JOIN org.OrgMemberInfo AS am ON appt.OrgMemberId = am.OrgMemberId
        LEFT JOIN org.OrgMemberContactInfo AS amc ON am.OrgMemberId = amc.OrgMemberId
        LEFT JOIN mst.MasterRoles AS mr ON amc.Role = mr.RoleId
        WHERE appt.ClientId = @ClientId
          AND appt.OrganizationId = @OrganizationId
          AND appt.StartDate <= GETUTCDATE()
          AND appt.IsDeleted = 0
          AND appt.IsActive = 1
          AND appt.isNonPatient = 0
        ORDER BY appt.StartDate DESC, appt.StartTime DESC
    ),

    UpcomingAppointment AS (
        SELECT TOP 1
            appt.AppointmentId,
            appt.AppointmentTypeId,
            appt.ClientId,
            appt.StartDate,
            appt.StartTime,
            appt.EndTime,
            appt.Notes,
            appt.OrgMemberId,
            appt.isNonPatient,
            appt.LocationID,
            ISNULL(
                dbo.udf_DecryptText(ci.Guid, ci.FirstName) + ' ' + 
                ISNULL(dbo.udf_DecryptText(ci.Guid, ci.MiddleInitail), '') + ' ' + 
                dbo.udf_DecryptText(ci.Guid, ci.LastName), '') AS PatientName,
            ci.ImageUrl AS PatientProfileImg,
            appt.isRecurring,
            0 AS isLastAppointment,
            1 AS isUpcomingAppointment,
            am.FirstName + ' ' + am.LastName AS StaffName,
            am.ImageUrl AS ProviderProfileImg,
            amc.Role AS RoleId,
            mr.RoleName,
            appt.IsActive,
            appt.ColorID,
            appt.ChooseRoom,
            appt.ModifierId,
            appt.ServiceUnit,
            appt.StatusId,
            appt.Fees,
            appt.RecurringAppointmentId
        FROM pat.ClientAppointments AS appt
        INNER JOIN pat.ClientInfo AS ci ON appt.ClientId = ci.ClientId
        LEFT JOIN org.OrgMemberInfo AS am ON appt.OrgMemberId = am.OrgMemberId
        LEFT JOIN org.OrgMemberContactInfo AS amc ON am.OrgMemberId = amc.OrgMemberId
        LEFT JOIN mst.MasterRoles AS mr ON amc.Role = mr.RoleId
        WHERE appt.ClientId = @ClientId
          AND appt.OrganizationId = @OrganizationId
          AND appt.StartDate > GETUTCDATE()
          AND appt.IsDeleted = 0
          AND appt.IsActive = 1
          AND appt.isNonPatient = 0
        ORDER BY appt.StartDate ASC, appt.StartTime ASC
    )

    SELECT * FROM LastAppointment
    UNION ALL
    SELECT * FROM UpcomingAppointment;
END;