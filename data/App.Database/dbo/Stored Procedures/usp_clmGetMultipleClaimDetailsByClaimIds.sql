-- usp_clmGetMultipleClaimDetailsByClaimIds '13,17'
CREATE PROCEDURE [dbo].[usp_clmGetMultipleClaimDetailsByClaimIds] @ClaimIds VARCHAR(100)
AS
BEGIN
    DECLARE @Claim_IDs TABLE (claim_id INT)

    INSERT INTO @Claim_IDs
    (
        claim_id
    )
    SELECT DISTINCT
        [value]
    FROM string_split(@ClaimIds, ',')

    DECLARE @tempClaimInfo TABLE
    (
        CliamId INT,
        PatientId INT,
        ProviderId INT,
        AppointmentId INT
    )

    INSERT INTO @tempClaimInfo
    (
        CliamId,
        PatientId,
        ProviderId,
        AppointmentId
    )
    SELECT cl.ClaimId,
           PatientId,
           ProviderId,
           AppointmentId
    FROM [clm].[Claims] cl
    WHERE cl.ClaimId IN (
                            SELECT claim_id FROM @Claim_IDs
                        )


    SELECT Distinct
        tcl.AppointmentId,
        tcl.CliamId,
        tcl.PatientId,
           dbo.udf_DecryptText(ACI.GUID,ACI.FirstName) AS pat_name_f,
		   dbo.udf_DecryptText(ACI.GUID,ACI.LastName) AS pat_name_l,
        ACI.GenderExpressionId AS pat_sex,
        dbo.udf_DecryptText(ACI.GUID,ACI.DOB) AS pat_dob,
           ACA.PrimaryAddress AS pat_addr_1,
		   dbo.udf_DecryptText(ACA.GUID,ACA.CityName) AS pat_city,
        (
            select StateShortName from [mst].[MasterState] where StateId = ACA.StateId
        ) AS pat_state,
         dbo.udf_DecryptText(ACA.GUID,ACA.ZipCode) AS pat_zip,
        AMI.FirstName AS prov_name_f,
        AMI.LastName AS prov_name_l,
        AMI.MiddleName AS prov_name_m,
        FI.TaxId AS bill_taxid,
        FI.StreetAddress1 AS bill_addr_1,
        FI.City AS bill_city,
        (
            select StateShortName from mst.[MasterState] where StateId = FI.State
        ) AS bill_state,
        FI.ZipCode AS bill_zip,
        FI.NPI2 AS bill_npi,
        FI.PracticeName as bill_name,
        PME.NPI AS prov_npi,
        PA.StartDate AS from_date,
        PA.StartDate AS thru_date,
        AMISI.InsuranceID AS ins_number,
        IC.CarrierPayerID as payerid,
        IC.Name as payer_name,
        IPD.RelationshipId AS relation,
		IPD.RelationshipId AS pat_rel,
       dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonAddress) AS ins_addr_1,
        (
            select StateShortName from [mst].[MasterState] where StateId = IPD.StateId
        ) as ins_state,
          dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonLastName) AS ins_name_l,
          -- IPD.ZipCode as ins_zip,
		    dbo.udf_DecryptText(IPD.GUID,IPD.ZipCode) AS ins_zip,
        IPD.InsuredPersonBirthDate as ins_dob,
         dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonFirstName) AS ins_name_f,
        IPD.InsuredPersonGenderId as ins_sex,
       dbo.udf_DecryptText(IPD.GUID,IPD.CityName) AS ins_city,
          dbo.udf_DecryptText(AMISI.GUID,AMISI.InsuranceGroupName) AS ins_group,
        AMISI.InsurancePlanName as ins_plan,
        --EC.ins_addr_1,
        --EC.ins_state,
        --EC.ins_name_l,
        --EC.plan_number as ins_plan,
        --EC.group_number as ins_group,
        --EC.ins_zip,
        --EC.ins_dob,
        --EC.ins_number,
        --EC.ins_name_f,
        --EC.ins_name_l,
        --EC.ins_sex,
        --EC.ins_city,

        -- Subquery to aggregate multiple rows of procedure-related information using FOR XML PATH
        ISNULL(STUFF(
                        (
                            SELECT ', ' + PRC.CPTCode + ' ' + PRC.Modifier + ' ' + CONVERT(NVARCHAR(MAX), PRC.Fee)
                            FROM [org].[AppointmentTypeInfo] ATI
                                LEFT JOIN [org].[Procedure] PRC
                                    ON PRC.ProcedureAppointmentId = ATI.AppointmentTypeId
                            WHERE ATI.AppointmentId = tcl.AppointmentId
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'),
                        1,
                        2,
                        ''
                    ),
               ''
              ) AS ProcedureDetails,
        ISNULL(STUFF(
                        (
                            SELECT ', ' + CASE
                                              WHEN ISNUMERIC(D.DiagnosisCode) = 1 THEN
                                                  D.DiagnosisCode + ' '
                                              ELSE
                                                  ''
                                          END + CAST(D.BillingOrder AS NVARCHAR(MAX))
                            FROM [prog].[ProgressNoteDiagnosis] D
                                JOIN [prog].[Assessment] A
                                    ON D.AssessmentId = A.AssessmentId
                            WHERE A.ClientId = tcl.PatientId
                            FOR XML PATH(''), TYPE
                        ).value('.', 'NVARCHAR(MAX)'),
                        1,
                        2,
                        ''
                    ),
               ''
              ) AS DiagnosisNames
    FROM @tempClaimInfo tcl
        Inner join [pat].[ClientInfo] ACI
            on ACI.ClientId = tcl.PatientId
        LEFT JOIN [pat].[ClientAddressContactInfo] ACA
            ON ACI.ClientId = ACA.ClientId
        LEFT JOIN [pat].[ClientAppointments] PA
            ON PA.AppointmentId = tcl.AppointmentId
        Left JOIN [org].[OrgFacilitiesSetupInfo] FI
            ON FI.OrganizationId = PA.OrganizationId
        LEFT JOIN [org].[OrgMemberInfo] AMI
            ON PA.OrgMemberId = AMI.OrgMemberId
        LEFT JOIN [org].[OrgMemberContactInfo] AMD
            ON PA.OrgMemberId = AMD.OrgMemberId
        LEFT JOIN [org].[OrgMemberEducationAndCred] PME
            ON AMI.OrgMemberId = PME.OrgMemberId
        LEFT JOIN [pat].[ClientInsuranceAndSubscriberInfo] AMISI
            ON ACI.ClientId = AMISI.ClientId
               AND AMISI.InsuranceTypeId = 1
        LEFT JOIN [clm].[InsuranceCompanies] IC
            ON IC.InsuranceCompanyId = AMISI.InsuranceCompanyId
        LEFT JOIN [clm].[EligibilityCheck] EC
            ON EC.Id = ACI.ClientId
        LEFT JOIN [pat].[InsuredPersonDetails] IPD
            ON AMISI.ClientInsuranceAndSubscriberInfoId = IPD.ClientInsuranceAndSubscriberInfoId
    WHERE ACI.ClientId = tcl.PatientId
          and AMISI.IsActive = 1

END

--select * from  [pat].[InsuredPersonDetails] where ClientId in (104,105)
--select * from master.MasterGender