CREATE         PROCEDURE [dbo].[usp_GetClientDemographicInfoById]             
    @ClientId int            
AS            
BEGIN            
             
  SELECT             
        OrganizationId,            
        ClientId,            
        ImageUrl As ImageData ,                     
        FormerNames,            
        PronounsId,            
  [dbo].[udf_DecryptText](Guid, MRN) As MRN,            
        [dbo].[udf_DecryptText](Guid, PreferredName) As PreferredName,            
        [dbo].[udf_DecryptText](Guid, DOB) As DOB,            
        [dbo].[udf_DecryptText](Guid, LastName) As LastName,            
        [dbo].[udf_DecryptText](Guid, FirstName) As FirstName,            
        GenderAssignedId,            
        GenderExpressionId,            
        [dbo].[udf_DecryptText](Guid, SSN) As SSN,            
  [dbo].[udf_DecryptText](Guid, MiddleInitail) As MiddleInitial,            
        MaritalStatusId,            
        RaceId,            
        EthinicityId,                    
        IsActive,            
        Suffix,            
        IsSignatureOnFile,  
  FinancialSignatureData,  
        IsNoticesOnFile,            
        HasPortalAccess,            
        IsLock,            
        [dbo].[udf_DecryptText](Guid, EmailId) As EmailId,            
        [dbo].[udf_DecryptText](Guid, Username) As Username,            
  [dbo].[udf_DecryptText](Guid, Password) AS Password,            
        Notes    ,    
  timeZoneId,    
  timeZoneName    
    FROM pat.ClientInfo                 
 WHERE ClientId = @ClientId            
 And IsActive=1                
    And IsDeleted = 0 ;              
             
 --Guardian Details            
            
            
 Select            
 GuardianId,            
 ClientId,            
 [dbo].[udf_DecryptText](guid, FirstName) As FirstName,            
 [dbo].[udf_DecryptText](guid, MiddleInitail) As MiddleInitail,            
 [dbo].[udf_DecryptText](guid, LastName) As LastName,            
 [dbo].[udf_DecryptText](guid, DOB) As DOB,            
 [dbo].[udf_DecryptText](guid, Phones) As Phones,            
 [dbo].[udf_DecryptText](guid, Email) As Email,            
 Suffix,            
 RelationshipId            
 From pat.[GuardianDetails]         
 WHERE ClientId = @ClientId            
 And IsActive=1                
    And IsDeleted = 0 ;              
            
 --Referral Deatils            
 Select            
 ReferralId,            
 ClientId    ,        
 ReferralSourceId,            
 [dbo].[udf_DecryptText](guid, ReferralFullName) As ReferralFullName ,            
 [dbo].[udf_DecryptText](guid, Address) As Address ,            
 [dbo].[udf_DecryptText](guid, Organization) As Organization,            
 [dbo].[udf_DecryptText](guid, ReferralPhone) As ReferralPhone,            
 [dbo].[udf_DecryptText](guid, ReferralEmail) As ReferralEmail            
 From pat.[ReferralSource]             
 WHERE ClientId = @ClientId            
 And IsActive=1                
    And IsDeleted = 0 ;              
             
 --Practice Assignment Details            
            
 Select            
 PracticeAssignmentId,            
 ClientId      ,      
 PrescribingClinicianId ,             
    TherapistId       ,            
    PrimaryLocationId      ,            
    PrimaryDiagnosis                
 From pat.[PracticeAssignment]         
 WHERE ClientId = @ClientId            
 And IsActive=1                
    And IsDeleted = 0 ;              
            
END