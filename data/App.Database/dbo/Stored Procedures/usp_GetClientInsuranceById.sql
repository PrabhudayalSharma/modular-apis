CREATE   PROCEDURE [dbo].[usp_GetClientInsuranceById]  
    @ClientId INT,
    @InsuranceTypeId INT
AS      
BEGIN
    -- Selecting the client insurance and subscriber information along with the insured person details
    SELECT  
	    ci.ClientId,
        ci.ClientInsuranceAndSubscriberInfoId,
        [dbo].[udf_DecryptText](ci.Guid, ci.InsuranceCompanyName) AS InsuranceCompanyName, 
        [dbo].[udf_DecryptText](ci.Guid, ci.InsuranceCompanyAddress) AS InsuranceCompanyAddress, 
        [dbo].[udf_DecryptText](ci.Guid, ci.InsuranceGroupName) AS InsuranceGroupName, 
        [dbo].[udf_DecryptText](ci.Guid, ci.InsurancePlanName) AS InsurancePlanName, 
        [dbo].[udf_DecryptText](ci.Guid, ci.InsuranceIdNumber) AS InsuranceIdNumber, 
        [dbo].[udf_DecryptText](ci.Guid, ci.PrimaryInsuranceNotes) AS PrimaryInsuranceNotes, 
        ci.InsuranceIssueDate,
        ci.IsClientAndInsuredPersonSame,
        ci.InsuranceEndDate,
        ci.InsuranceID,
        ci.InsuranceTypeId,
        ci.Copay,
        ci.Coinsurance,
        ci.Deductible,
        ci.InsuranceCompanyId,
        ci.InsuranceFrontImageUrl,
        ci.InsuranceBackImageUrl,
        ci.InsuredPersonDetailsInsuredPersonId,
        ci.ClientInsurancesInfoClientInsurancesInfoId,        
        ci.IsActive
    FROM 
        pat.ClientInsuranceAndSubscriberInfo ci
    LEFT JOIN 
        pat.InsuredPersonDetails ipd ON ci.ClientInsuranceAndSubscriberInfoId = ipd.ClientInsuranceAndSubscriberInfoId
    WHERE 
        ci.ClientId = @ClientId  
        AND ci.InsuranceTypeId = @InsuranceTypeId  
        AND ci.IsActive = 1          
        AND ci.IsDeleted = 0;

    --Insured Person Details
	SELECT          
        ipd.ClientId AS InsuredPersonClientId,
        ipd.InsuredPersonId,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonFirstName) AS InsuredPersonFirstName,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonLastName) AS InsuredPersonLastName,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonMiddleName) AS InsuredPersonMiddleName,
        ipd.InsuredPersonGenderId,
        ipd.InsuredPersonBirthDate,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonPhone) AS InsuredPersonPhone,
        ipd.RelationshipId,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonAddress) AS InsuredPersonAddress,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.InsuredPersonApartmentOrUnit) AS InsuredPersonApartmentOrUnit,
        ipd.CountryId,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.CityName) AS CityName,
        ipd.StateId,
        [dbo].[udf_DecryptText](ipd.Guid, ipd.ZipCode) AS ZipCode,
        ipd.SuffixId        
    FROM 
        pat.ClientInsuranceAndSubscriberInfo ci
     Right JOIN 
        pat.InsuredPersonDetails ipd ON ci.ClientInsuranceAndSubscriberInfoId = ipd.ClientInsuranceAndSubscriberInfoId
    WHERE 
        ci.ClientId = @ClientId  
        AND ci.InsuranceTypeId = @InsuranceTypeId  
        AND ci.IsActive = 1          
        AND ci.IsDeleted = 0;

END;