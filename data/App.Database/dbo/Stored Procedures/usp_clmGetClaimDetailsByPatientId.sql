
--[usp_clmGetClaimDetailsByPatientId] 4,1431,13,1
CREATE PROCEDURE [dbo].[usp_clmGetClaimDetailsByPatientId]
    @PatientId INT,
    @AppointmentId INT,
    @ClaimId INT,
    @InsuranceTypeId INT
AS
BEGIN
    SELECT
	       --ACI.FirstName AS pat_name_f,
        --   ACI.LastName AS pat_name_l,
		   dbo.udf_DecryptText(ACI.GUID,ACI.FirstName) AS pat_name_f,
		   dbo.udf_DecryptText(ACI.GUID,ACI.LastName) AS pat_name_l,
           ACI.GenderExpressionId AS pat_sex,
           --ACI.DOB AS pat_dob, 
		   dbo.udf_DecryptText(ACI.GUID,ACI.DOB) AS pat_dob,
           ACA.PrimaryAddress AS pat_addr_1,
		   dbo.udf_DecryptText(ACA.GUID,ACA.CityName) AS pat_city,
          -- ACA.CityName AS pat_city,
           (
               select StateShortName from [mst].[MasterState] where StateId = ACA.StateId
           ) AS pat_state,
           --ACA.ZipCode AS pat_zip,
		   dbo.udf_DecryptText(ACA.GUID,ACA.ZipCode) AS pat_zip,
           AMI.FirstName AS prov_name_f,
           AMI.LastName AS prov_name_l,
           AMI.MiddleName AS prov_name_m,
           FI.TaxId AS bill_taxid,
           FI.StreetAddress1 AS bill_addr_1,
           FI.City AS bill_city,
		  -- FI.State AS bill_state,
           (
               select StateShortName from [mst].[MasterState] where StateId = FI.State
           ) AS bill_state,
           FI.ZipCode AS bill_zip,
           FI.NPI2 AS bill_npi,
           FI.PracticeName as bill_name,
           PME.NPI AS prov_npi,
           PA.StartDate AS from_date,
           PA.StartDate AS thru_date,
           AMISI.InsuranceID AS ins_number,
		   --dbo.udf_DecryptText(AMISI.GUID,AMISI.InsuranceID) AS ins_number,
           IPD.RelationshipId AS pat_rel,
           IC.CarrierPayerID as payerid,
           IC.Name as payer_name,
           --IPD.InsuredPersonAddress as ins_addr_1,
		   dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonAddress) AS ins_addr_1,
           (
               select StateShortName from [mst].[MasterState] where StateId = IPD.StateId
           ) as ins_state,
           --IPD.InsuredPersonLastName as ins_name_l,
		    dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonLastName) AS ins_name_l,
          -- IPD.ZipCode as ins_zip,
		    dbo.udf_DecryptText(IPD.GUID,IPD.ZipCode) AS ins_zip,
           IPD.InsuredPersonBirthDate as ins_dob,
           --IPD.InsuredPersonFirstName as ins_name_f,
		    dbo.udf_DecryptText(IPD.GUID,IPD.InsuredPersonFirstName) AS ins_name_f,
           IPD.InsuredPersonGenderId as ins_sex,
           --IPD.CityName as ins_city,
		    dbo.udf_DecryptText(IPD.GUID,IPD.CityName) AS ins_city,
           --AMISI.InsuranceGroupName as ins_group,
		    dbo.udf_DecryptText(AMISI.GUID,AMISI.InsuranceGroupName) AS ins_group,
           AMISI.InsurancePlanName as ins_plan,
           --EC.ins_addr_1,  
           --EC.ins_state,  
           --EC.ins_name_l,  
           --EC.plan_number as ins_plan,  
           --EC.group_number as ins_group,  
           --EC.ins_zip,  
           --EC.ins_dob,  
           ----EC.ins_number,  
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
                               WHERE ATI.AppointmentId = @AppointmentId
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
                               WHERE A.ClientId = @PatientId
                               FOR XML PATH(''), TYPE
                           ).value('.', 'NVARCHAR(MAX)'),
                           1,
                           2,
                           ''
                       ),
                  ''
                 ) AS DiagnosisNames
    FROM [pat].[ClientInfo] ACI
        LEFT JOIN [pat].[ClientAddressContactInfo] ACA
            ON ACI.ClientId = ACA.ClientId
        LEFT JOIN [pat].[ClientAppointments] PA
            ON PA.AppointmentId = @AppointmentId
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
    WHERE ACI.ClientId = @PatientID
          and AMISI.IsActive = 1
END;


--select top 100 * from    [Agency].[AgencyFacilitiesSetupInfo]   
--select top 1 * from     [clm].[EligibilityCheck]   
--select * from   [Agency].[AgencyClientInsuranceAndSubscriberInfo] 