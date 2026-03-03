  
  
CREATE    PROCEDURE [dbo].[usp_GetClientConsentDetails] -- 3
 @ClientId INT  
AS   
BEGIN  
  
   SELECT               
        OrganizationId,              
        ClientId,  
		ImageUrl,
		GenderAssignedId,
		IsLock,
		IsActive,
		[dbo].[udf_DecryptText](Guid, MRN) As MRN, 
		[dbo].[udf_DecryptText](Guid, PreferredName) As PreferredName, 
  [dbo].[udf_DecryptText](Guid, FirstName) As FirstName,    
  [dbo].[udf_DecryptText](Guid, MiddleInitail) As MiddleInitail,         
        [dbo].[udf_DecryptText](Guid, LastName) As LastName,              
        [dbo].[udf_DecryptText](Guid, DOB) As DOB   
   FROM pat.ClientInfo                   
   WHERE ClientId = @ClientId              
   And (IsActive=1 OR IsActive=0) And IsDeleted = 0 ;   
  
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
    And IsActive=1 And IsDeleted = 0 ;     
  
   Select       
        ClientContactInfoId,    
        ContactTypeId ,       
        SecondaryContactTypeId ,       
        [dbo].[udf_DecryptText](guid, Phone) As Phone ,       
        [dbo].[udf_DecryptText](guid, SecondaryPhone) As SecondaryPhone  ,       
        PreferenceId ,       
        [dbo].[udf_DecryptText](guid, PrimaryEmail) As PrimaryEmail  ,       
        [dbo].[udf_DecryptText](guid, SecondaryEmail) As SecondaryEmail  ,       
        AppointmentRemindersId      
      
   from pat.ClientContactInfo      
   WHERE ClientId = @ClientId            
   And IsActive=1 And IsDeleted = 0 ;    
     
END