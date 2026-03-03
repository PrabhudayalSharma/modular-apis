CREATE PROCEDURE [dbo].[pat_GetProvidersForPatient]
    @OrganizationId INT,
	@OrgMemberUserId INT = null
    

AS
BEGIN
    SET NOCOUNT ON;

    -- Temporary table to hold therapist details
    CREATE TABLE #Therapists
    (
        OrgMemberUserId INT,
        FirstName NVARCHAR(50),
        MiddleName NVARCHAR(50),
        LastName NVARCHAR(50),
        Address NVARCHAR(250),
        CityName NVARCHAR(100),
        ZipCode NVARCHAR(20),
        DegreeName NVARCHAR(100),
        DateOfBirth DATE,
        ImageUrl NVARCHAR(250),
		UserId INT
    );

    -- Insert therapist details with address and education
    INSERT INTO #Therapists
    SELECT
        t.OrgMemberId AS OrgMemberUserId,
        t.FirstName,
        t.MiddleName,
        t.LastName,
        a.StreetAddress AS Address,
        a.City AS CityName,
        a.ZipCode,
        e.Degree AS DegreeName,
        t.DateOfBirth,
        t.ImageUrl,
		t.UserId
    FROM org.OrgMemberInfo t
    LEFT JOIN org.OrgMemberContactInfo a ON t.OrgMemberId = a.OrgMemberId
    LEFT JOIN org.OrgMemberEducationAndCred e ON t.OrgMemberId = e.OrgMemberId
    WHERE 
        t.OrganizationId = @OrganizationId
        AND t.IsClinicalMember = 1
		AND (@OrgMemberUserId IS NULL OR t.OrgMemberId = @OrgMemberUserId)

    -- Select the therapist details first
    SELECT * FROM #Therapists;

    -- Retrieve therapists' specialties
    SELECT 
        th.OrgMemberUserId,
        s.SpecialityName,
		s.SpecialityID
    FROM #Therapists th
    INNER JOIN org.OrgMembersSpeciality os ON th.OrgMemberUserId = os.OrgMemberUserId
    INNER JOIN mst.MasterSpecialitys s ON os.SpecialityID = s.SpecialityID
    WHERE 
        s.IsActive = 1 
        AND s.IsDeleted = 0;
		 

    -- Retrieve therapists' availability
    SELECT
        th.OrgMemberUserId,
        a.OrgMemberAvailabilityId,
        a.DayId,
        a.isAvailable,
        a.LocationId,
        a.Date AS AvailabilityDate
    FROM #Therapists th
    INNER JOIN org.OrgMemberAvailability a ON th.OrgMemberUserId = a.OrgMemberUserId
    WHERE 
        a.IsDeleted = 0;

    -- Drop the temporary table
    DROP TABLE #Therapists;
END;

/*
EXEC dbo.pat_GetProvidersForPatient @OrganizationId = 1 ,
									@OrgMemberUserId =1
*/