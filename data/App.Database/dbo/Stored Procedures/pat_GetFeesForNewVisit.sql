
CREATE PROCEDURE pat_GetFeesForNewVisit
    @OrgMemberId INT,
	@OrganizatonId INT
AS
BEGIN
    DECLARE @Role INT;

    -- Retrieve the role for the specified OrgMemberId
    SELECT @Role = omc.Role 
    FROM org.OrgMemberContactInfo omc 
    WHERE omc.OrgMemberId = @OrgMemberId;

    -- Check the role and select the appropriate fee
    IF @Role = 11
    BEGIN
        SELECT p.ProcedureAppointmentId ,p.Fee , p.ColorAssignedId ,p.ServiceUnit,p.Modifier
        FROM org.[Procedure] p 
        WHERE p.NewVisitTherapist = 1
		AND p.OrganizationId =@OrganizatonId
		and isdeleted=0 and isactive=1
    END
    ELSE
    BEGIN
        SELECT p.ProcedureAppointmentId , p.Fee , p.ColorAssignedId,p.ServiceUnit,p.Modifier
        FROM org.[Procedure] p 
        WHERE p.NewVisitSpecialist = 1
		AND p.OrganizationId =@OrganizatonId
		and isdeleted=0 and isactive=1
    END;
END;