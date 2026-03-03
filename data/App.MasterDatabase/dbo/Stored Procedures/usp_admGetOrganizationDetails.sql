CREATE       procedure dbo.usp_admGetOrganizationDetails     --   1,100  
@pageNumber INT              
,@pageSize INT              
,@sortColumn VARCHAR(100) = 'CreatedOn'              
,@sortOrder VARCHAR(10) = ''              
,@searchText VARCHAR(250) = ''              
as              
BEGIN          
select * from (              
select               
O.OrganizationId,          
[dbo].[udf_DecryptText](guid,O.UserName) [UserName],              
[dbo].[udf_DecryptText](guid,O.password) [password],              
O.CreatedBy,              
O.CreatedOn,              
O.IsActive,              
O.IsDeleted,          
O.DeletedBy,          
OD.OrganizationName,          
OD.Email,          
OD.ImagePath,       
O.UserTimeZone , 
OD.BusinessName,
--(SELECT COUNT(*)           
--FROM SupportTicket ST           
-- WHERE ST.OrganizationId = O.OrganizationId           
--   AND ST.IsDeleted = 0) AS SupportTickets,          
--(SELECT COUNT(*)           
--From AgencyMemberInfo AI          
--WHERE AI.OrganizationId = O.OrganizationId           
-- AND AI.IsDeleted = 0) AS Providers          
          
isnull(O.LastModifiedOn,O.CreatedOn) LastModifiedOn,          
          
COUNT(CASE WHEN O.isactive IN (0, 1) AND O.IsDeleted=0 THEN 1 END) OVER ()  AS total_record           
from dbo.Organizations O          
INNER JOIN           
     dbo.OrganizationsDetail OD ON O.OrganizationId = OD.OrganizationId          
          
) org              
          
where isnull(org.IsDeleted,0)=0               
 AND (( ISNULL(@searchText, '') <> '' and              
   (              
   ORG.OrganizationName LIKE '%' + @searchText + '%'                     
   )              
  )               
  OR ISNULL(@searchText, '') = '')              
ORDER BY (CASE WHEN @sortcolumn = 'OrganizationName' AND @sortorder = 'asc' THEN org.[OrganizationName]  END  ) ASC ,              
(CASE WHEN @sortcolumn = 'OrganizationName'   AND @sortorder = 'desc' THEN org.[OrganizationName]  END  ) DESC  ,                  
(CASE WHEN @sortcolumn = 'CreatedOn'  THEN org.[CreatedOn]  END ) DESC              
offset @pagesize * (@pagenumber - 1) ROWS              
FETCH NEXT @pagesize ROWS ONLY;              
              
END