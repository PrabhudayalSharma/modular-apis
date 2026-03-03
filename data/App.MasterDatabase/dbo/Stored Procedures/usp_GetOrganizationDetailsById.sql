CREATE        PROCEDURE usp_GetOrganizationDetailsById -- 91      
    @OrganizationId INT          
AS          
BEGIN          
    SELECT           
        O.OrganizationId,          
        O.UserTimeZone,    
        OD.Email,          
        OD.OrganizationName,          
        OD.OrganizationTypeId,             
        OD.IsActive,          
        OD.VIP,          
        OD.OrganizationDetails,          
        OD.ImagePath,          
        OD.ContactPersonFirstName,          
        OD.ContactPersonMiddleName,          
        OD.ContactPersonSuffix,          
        OD.City,          
        OD.ContactPersonLastName,          
        OD.ContactPersonMobileNo,          
        OD.CountryId,          
        OD.ContactPersonEmail,          
        OD.StateId,          
        OD.MobileNo,          
        OD.Address,          
        OD.ZipCode,          
        OD.ZipExtension,          
        OD.DatabaseDetailId,          
  OD.OrganizationAccountNumber,      
  Od.BusinessName,      
  OD.OrganizationDetails,      
        [dbo].[udf_DecryptText](guid, O.UserName) AS [UserName],            
            [dbo].[udf_DecryptText](guid, O.password) AS [Password],           
        OD.OpeningTime 
		,ms.StateName as State           
 ,mc. CountryName as  CountryName 
    FROM           
        Organizations O          
    INNER JOIN           
        OrganizationsDetail OD ON O.OrganizationId = OD.OrganizationId     
		LEFT JOIN dbo.MasterCountries mc ON OD.CountryID = mc.CountryID     
        LEFT JOIN dbo.MasterState ms ON OD.stateId = ms.stateId
    WHERE           
        O.OrganizationId = @OrganizationId          
  And O.IsActive IN (1,0)          
  And O.IsDeleted = 0 ;          
END