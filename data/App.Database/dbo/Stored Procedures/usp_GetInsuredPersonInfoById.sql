  
CREATE     PROCEDURE usp_GetInsuredPersonInfoById      @ClientId INT AS BEGIN SELECT  top 1       
        cl.OrganizationId,        
        cl.ClientId,  
  --cli.clientContactinfoId,  
  --cla.clientAddressContactInfoId,  
        [dbo].[udf_DecryptText](cl.Guid, cl.DOB) As DOB,        
        [dbo].[udf_DecryptText](cl.Guid, cl.LastName) As LastName,        
        [dbo].[udf_DecryptText](cl.Guid, cl.FirstName) As FirstName,        
        cl.GenderAssignedId,                    
        [dbo].[udf_DecryptText](cl.Guid, cl.MiddleInitail) As MiddleInitail,        
        cl.Suffix,    
  [dbo].[udf_DecryptText](cli.Guid, cli.Phone) As Phone,  
  [dbo].[udf_DecryptText](cla.Guid, cla.PrimaryAddress) As PrimaryAddress,  
  [dbo].[udf_DecryptText](cla.Guid, cla.AptOrUnit) As AptOrUnit,  
  [dbo].[udf_DecryptText](cla.Guid, cla.CityName) As CityName,  
  cla.StateId,  
  cla.ZipCode  
    FROM pat.ClientInfo cl   
 Left Join pat.clientContactINfo cli on cl.ClientId = cli.ClientId  
 left join pat.clientAddressContactInfo cla on cl.ClientId=cla.ClientId  
   
   
 WHERE cl.ClientId = @ClientId        
 And cl.IsActive=1            
    And cl.IsDeleted = 0 ;     End;