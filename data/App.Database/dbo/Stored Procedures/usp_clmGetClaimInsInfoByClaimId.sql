-- usp_clmGetClaimInsInfoByClaimId 13,1
CREATE PROCEDURE [dbo].[usp_clmGetClaimInsInfoByClaimId]
(
    @ClaimId INT,
    @InsuranceTypeId INT
)
AS
BEGIN
    SELECT AMISI.InsuranceID AS ins_number,
           IPD.RelationshipId AS relation,
           IC.CarrierPayerID AS payerid,
           IC.Name AS payer_name,
           IPD.InsuredPersonAddress AS ins_addr_1,
           (
               SELECT StateShortName FROM [mst].[MasterState] WHERE StateId = IPD.StateId
           ) AS ins_state,
           IPD.InsuredPersonLastName AS ins_name_l,
           IPD.ZipCode AS ins_zip,
           IPD.InsuredPersonBirthDate AS ins_dob,
           IPD.InsuredPersonFirstName AS ins_name_f,
           IPD.InsuredPersonGenderId AS ins_sex,
           IPD.CityName AS ins_city,
           AMISI.InsuranceGroupName AS ins_group,
           AMISI.InsurancePlanName AS ins_plan
    FROM [clm].[ClaimInsuranceInfo] AMISI
        LEFT JOIN [clm].[InsuranceCompanies] IC
            ON IC.InsuranceCompanyId = AMISI.InsuranceCompanyId
        LEFT JOIN [pat].[InsuredPersonDetails] IPD
            ON AMISI.PatientInsuranceId = IPD.ClientInsuranceAndSubscriberInfoId
    WHERE AMISI.claimId = @ClaimId
          AND AMISI.InsuranceTypeId = @InsuranceTypeId
END;