CREATE PROCEDURE [dbo].[usp_clmGetEligibilityPatientById]
    -- Add the parameters for the stored procedure here
    @ClientId INT
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    -- Insert statements for procedure here
    SELECT dbo.udf_DecryptText(PT.GUID,PT.FirstName)  AS FirstName,
           dbo.udf_DecryptText(PT.GUID,PT.LastName) AS LastName,
           PRV.FirstName AS ProviderFirstName,
           PRV.LastName AS ProviderLastName,
           PRA.NPI AS NPI,
           PI.InsuranceID AS GroupOrPolicyNo,
           IC.CarrierPayerID AS CarrierPayerID
    FROM [pat].[ClientInfo] PT
        --left join [pat].[ClientAppointments] AP on AP.ClientId=PT.ClientId

        left join [pat].[PracticeAssignment] APA
            on APA.ClientId = PT.ClientId
        left join [org].[OrgMemberInfo] PRV
            on PRV.orgMemberId = APA.PrescribingClinicianId
        left join [org].[OrgMemberEducationAndCred] PRA
            on PRA.orgMemberId = PRV.orgMemberId
        left join [pat].[ClientInsuranceAndSubscriberInfo] PI
            on PI.ClientId = PT.ClientId
               and PI.InsuranceTypeId = 1
        left join [clm].[InsuranceCompanies] IC
            ON IC.InsuranceCompanyId = PI.InsuranceCompanyId
    WHERE PT.ClientId = @ClientId
          AND PT.IsActive = 1
          AND PT.IsDeleted = 0


END