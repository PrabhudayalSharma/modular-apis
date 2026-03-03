

CREATE   PROCEDURE [usp_GetClientConsentById]  
 @ClientId INT,
 @FormTypeId INT
AS 
BEGIN

   SELECT
        PC.ConsentsId,
        PC.ClientId,
		PC.GuardianID  ,
		PC.Signature,       
		PC.SignOn,
		PC.FormTypeId,
		PC.status,
		PG.GuardianId,                         
        [dbo].[udf_DecryptText](PG.guid, PG.FirstName) As GuardianFirstName,            
        [dbo].[udf_DecryptText](PG.guid, PG.MiddleInitail) As GuardianMiddleInitail,            
        [dbo].[udf_DecryptText](PG.guid, PG.LastName) As GuardianLastName,            
        [dbo].[udf_DecryptText](PG.guid, PG.DOB) As GuardianDOB,            
        [dbo].[udf_DecryptText](PG.guid, PG.Phones) As GuardianPhones,            
        [dbo].[udf_DecryptText](PG.guid, PG.Email) As GuardianEmail,            
        PG.Suffix,            
        PG.RelationshipId   
        
   FROM pat.Consents  PC   
   Left Join   
   pat.[GuardianDetails] PG   on PG.GuardianId=PC.GuardianID      
   WHERE PC.ClientId = @ClientId  And PC.FormTypeId=@FormTypeId           
   And PC.IsActive=1 And PC.IsDeleted = 0 ; 

END