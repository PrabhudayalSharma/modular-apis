

Create   procedure dbo.usp_adm_GetClientRequestList
@pageNumber INT   =1 
,@pageSize INT    =10
,@sortColumn VARCHAR(100) = 'LastModifiedOn'    
,@sortOrder VARCHAR(10) = ''    
,@searchText VARCHAR(250) = ''  
,@ClientRequestId int=0
,@OrganizationId int=0
as
Begin
Set Nocount on  
Set Transaction Isolation Level Read Uncommitted;  

select * from (    
select   
ClientRequestId,
 [dbo].[udf_DecryptText](guid, FirstName) FirstName,         
[dbo].[udf_DecryptText](guid, MiddleName) MiddleName,         
 [dbo].[udf_DecryptText](guid, LastName) LastName, 
 [dbo].[udf_DecryptText](guid, ssn) ssn,         
[dbo].[udf_DecryptText](guid, PreferredName) PreferredName,         
convert(datetime2,[dbo].[udf_DecryptText](guid, DateOfBirth),101) DateOfBirth,         
 [dbo].[udf_DecryptText](guid, PersonalEmail) PersonalEmail,
 [dbo].[udf_DecryptText](guid, CountryName) CountryName,
 [dbo].[udf_DecryptText](guid, StreetAddress) StreetAddress,
 [dbo].[udf_DecryptText](guid, City) City,
 [dbo].[udf_DecryptText](guid, State) State,
 [dbo].[udf_DecryptText](guid, Zip) Zip,
 [dbo].[udf_DecryptText](guid, InsuranceCompany) InsuranceCompany,
  [dbo].[udf_DecryptText](guid, InsuranceID) InsuranceID,
  [dbo].[udf_DecryptText](guid, GroupNumber) GroupNumber,
  [dbo].[udf_DecryptText](guid, PolicyholderFName) PolicyholderFName,
 [dbo].[udf_DecryptText](guid, PolicyholderLName) PolicyholderLName,
  convert(datetime2,[dbo].[udf_DecryptText](guid, PhDateOfBirth),101) PhDateOfBirth,
 [dbo].[udf_DecryptText](guid, MobileNo) MobileNo,
Suffix,
genderId,
CountryId,
StateId,	
	Reason,
Status,
	OrganizationId,
isnull(LastModifiedOn,CreatedOn)	LastModifiedOn

,COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER () AS TotalRecord 
from [pat].ClientRequest where isnull(IsDeleted,0)=0 and isnull(IsActive,0)=1
and (@ClientRequestId=0 or ClientRequestId=@ClientRequestId)
and (@Organizationid=0 or OrganizationId=@Organizationid)
) org    
where     
  (( ISNULL(@searchText, '') <> '' and    
   (    
   ORG.FirstName LIKE '%' + @searchText + '%'    
   OR ORG.MiddleName LIKE '%' + @searchText + '%'    
   Or ORG.LastName LIKE '%' + @searchText + '%'      
   Or ORG.PersonalEmail LIKE '%' + @searchText + '%'    
   )    
  )     
  OR ISNULL(@searchText, '') = '')    
ORDER BY (CASE WHEN @sortcolumn = 'FirstName' AND @sortorder = 'asc' THEN org.[FirstName]  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'FirstName'   AND @sortorder = 'desc' THEN org.[FirstName]  END  ) DESC  ,     
(CASE WHEN @sortcolumn = 'MiddleName' AND @sortorder = 'asc' THEN org.[MiddleName]  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'MiddleName' AND @sortorder = 'desc'  THEN org.[MiddleName]  END ) DESC  ,  
(CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'asc'  THEN org.[LastName]  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'desc'  THEN org.[LastName]  END ) DESC  ,  
(CASE WHEN @sortcolumn = 'PersonalEmail' AND @sortorder = 'asc'  THEN org.[PersonalEmail]  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'PersonalEmail' AND @sortorder = 'desc'  THEN org.[PersonalEmail]  END ) DESC  , 
(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC    
offset @pagesize * (@pagenumber - 1) ROWS    
FETCH NEXT @pagesize ROWS ONLY;
End