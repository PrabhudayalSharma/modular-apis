CREATE         procedure [dbo].[usp_admGetOrganizationRequestList]  
@pageNumber INT      
,@pageSize INT      
,@sortColumn VARCHAR(100) = 'UpdatedDate'      
,@sortOrder VARCHAR(10) = ''      
,@searchText VARCHAR(250) = ''      
,@Id int=0      
as      
Begin      
      
select *,COUNT(1) OVER () AS totalrecords from (      
select distinct      
RequestID       
 ,r.OrganizationName       
 ,Address1       
 ,Address2       
 ,ApartmentNumber      
 ,r.UserTimeZone
 ,r.City       
--,'' State         
 --,'' CountryName  
 ,ms.StateName as State         
 ,mc. CountryName as  CountryName     
,r.CountryID       
,r.StateID       
 ,Zip       
,Latitude       
,Longitude       
 ,Description       
 ,r.Email       
 ,Favicon       
 ,Phone       
 ,Fax       
,r.IsActive       
,r.IsDeleted       
 ,Logo       
 ,r.ContactPersonFirstName       
 ,r.ContactPersonLastName       
 ,r.ContactPersonMiddleName       
 ,r.ContactPersonPhoneNumber       
 ,RequestType       
,r.OrganizationId       
,PlanId       
,ClientCount       
 ,Status       
,isnull(r.UpdatedBy , r.CreatedBy )  UpdatedBy      
 ,isnull( r.UpdatedDate ,r.CreatedDate) UpdatedDate      
,r.CreatedBy       
 , r.CreatedDate       
,r.DeletedBy       
 , r.DeletedDate       
 ,od.BusinessName       
,od.DatabaseDetailId       
 ,[dbo].[udf_DecryptText](guid,UserName) [UserName],      
[dbo].[udf_DecryptText](guid,password) [password]      
      
 from dbo.OrganizationRequest r left join       
 dbo.Organizations o on r.OrganizationId=o.OrganizationId      
  left join  dbo.OrganizationsDetail od on o.OrganizationId=od.OrganizationId   
  LEFT JOIN dbo.MasterCountries mc ON r.CountryID = mc.CountryID   -- Join with MasterCountry table  
  LEFT JOIN dbo.MasterState ms ON r.stateId = ms.stateId-- Join with MasterCountry table    
  where r.isdeleted=0    
) org where isnull(org.IsDeleted,0)=0       
 AND (( ISNULL(@searchText, '') <> '' and      
   (      
   ORG.OrganizationName LIKE '%' + @searchText + '%'         
   OR ORG.[UserName] LIKE '%' + @searchText + '%'      
   )      
  )       
  OR ISNULL(@searchText, '') = '')      
 AND (( ISNULL(@id,  0) <>  0 and      
   (      
   ORG.RequestID =  @id      
   )      
  )       
  OR ISNULL(@id, 0) = 0)      
      
      
ORDER BY (CASE WHEN @sortcolumn = 'OrganizationName' AND @sortorder = 'asc' THEN org.[OrganizationName]  END  ) ASC ,      
(CASE WHEN @sortcolumn = 'OrganizationName'   AND @sortorder = 'desc' THEN org.[OrganizationName]  END  ) DESC  ,       
      
(CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'asc' THEN org.[UserName]  END ) ASC ,      
(CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'desc' THEN org.[UserName]  END ) DESC,      
(CASE WHEN @sortcolumn = 'UpdatedDate'  THEN org.[UpdatedDate]  END ) DESC      
offset @pagesize * (@pagenumber - 1) ROWS      
FETCH NEXT @pagesize ROWS ONLY;      
      
End