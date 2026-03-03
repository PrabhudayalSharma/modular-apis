CREATE        PROCEDURE [dbo].[usp_GetClientAddressContactInfoById]           
    @ClientId int          
AS          
BEGIN    
    
Select   
 clientAddressContactInfoId,  
 [dbo].[udf_DecryptText](guid, PrimaryAddress) As PrimaryAddress ,     
 [dbo].[udf_DecryptText](guid, AptOrUnit) As AptOrUnit ,     
 [dbo].[udf_DecryptText](guid, CityName) As CityName ,     
 StateId,     
 ZipCode    
    
from pat.ClientAddressContactInfo     
 WHERE ClientId = @ClientId    
 And IsActive=1              
    And IsDeleted = 0 ;         
    
Select    
 clientMailingAddressId,  
 [dbo].[udf_DecryptText](guid, MailingAddress) As MailingAddress ,     
 [dbo].[udf_DecryptText](guid, MailingAptOrUnit) As MailingAptOrUnit ,     
 [dbo].[udf_DecryptText](guid, MailingCityName) As MailingCityName ,     
 MailingStateId,    
 MailingZipCode,    
 SameAsPrimaryAddress    
    
 from pat.ClientMailingAddress    
 WHERE ClientId = @ClientId          
 And IsActive=1              
    And IsDeleted = 0 ;         
    
    
Select     
 ClientContactInfoId,  
 ContactTypeId ,     
 SecondaryContactTypeId ,     
 [dbo].[udf_DecryptText](guid, Phone) As Phone ,     
 [dbo].[udf_DecryptText](guid, SecondaryPhone) As SecondaryPhone  ,     
 PreferenceId ,     
 [dbo].[udf_DecryptText](guid, PrimaryEmail) As PrimaryEmail  ,     
 [dbo].[udf_DecryptText](guid, SecondaryEmail) As SecondaryEmail  ,     
 --AppointmentRemindersId    
 ISNULL(AppointmentRemindersId, '') AS AppointmentRemindersId
    
from pat.ClientContactInfo    
 WHERE ClientId = @ClientId          
 And IsActive=1              
    And IsDeleted = 0 ;         
    
    
END