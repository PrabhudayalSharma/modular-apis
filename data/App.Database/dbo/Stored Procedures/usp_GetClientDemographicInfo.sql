--Use CatalystBehvOrganization
--sp_helptext usp_GetClientDemographicInfo
CREATE     procedure [dbo].[usp_GetClientDemographicInfo]        
 @pageNumber INT        
,@pageSize INT        
,@sortColumn VARCHAR(100) = 'LastModifiedOn'        
,@sortOrder VARCHAR(10) = ''        
,@searchText VARCHAR(250) = ''        
As        
Begin    
    
select * from (        
     
    
SELECT     
        OrganizationId,    
        ClientId,    
  [dbo].[udf_DecryptText](Guid, MRN) As MRN,    
        [dbo].[udf_DecryptText](Guid, DOB) As DOB,    
        [dbo].[udf_DecryptText](Guid, LastName) As LastName,    
        [dbo].[udf_DecryptText](Guid, FirstName) As FirstName,    
        [dbo].[udf_DecryptText](Guid, SSN) As SSN,    
  [dbo].[udf_DecryptText](Guid, MiddleInitail) As MiddleInitail,                 
        IsSignatureOnFile,    
        IsNoticesOnFile,    
        HasPortalAccess,    
        IsLock,    
        [dbo].[udf_DecryptText](Guid, EmailId) As EmailId,    
        [dbo].[udf_DecryptText](Guid, Username) As Username,    
  [dbo].[udf_DecryptText](Guid, Password) AS Password,    
  CreatedBy,        
        CreatedOn,CreatedIpAddress,LastModifiedBy,        
        isnull(LastModifiedOn,CreatedOn) LastModifiedOn,LastModifiedIpAddress,IsActive,        
        IsDeleted,DeletedBy,DeletedOn,        
        DeletedIpAddress,    
  COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER ()  AS totalrecords    
        FROM pat.ClientInfo ) org       
      
  where isnull(org.IsDeleted,0)=0         
        AND (( ISNULL(@searchText, '') <> '' and        
          (        
          ORG.FirstName LIKE '%' + @searchText + '%'        
          OR ORG.LastName LIKE '%' + @searchText + '%'        
          OR ORG.[UserName] LIKE '%' + @searchText + '%'        
          )        
         )         
         OR ISNULL(@searchText, '') = '')        
            
  ORDER BY (CASE WHEN @sortcolumn = 'FirstName' AND @sortorder = 'asc' THEN org.[FirstName]  END  ) ASC ,        
        (CASE WHEN @sortcolumn = 'FirstName'   AND @sortorder = 'desc' THEN org.[FirstName]  END  ) DESC  ,         
        (CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'asc' THEN org.[LastName]  END  ) ASC ,        
        (CASE WHEN @sortcolumn = 'LastName' AND @sortorder = 'desc'  THEN org.[LastName]  END ) DESC  ,         
        (CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'asc' THEN org.[UserName]  END ) ASC ,        
        (CASE WHEN @sortcolumn = 'UserName' AND @sortorder = 'desc' THEN org.[UserName]  END ) DESC,        
        (CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC        
        offset @pagesize * (@pagenumber - 1) ROWS        
        FETCH NEXT @pagesize ROWS ONLY;       
End