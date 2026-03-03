CREATE   procedure dbo.usp_ecm_GetEducationContentList
 @pageNumber INT   =1 
,@pageSize INT    =10
,@sortColumn VARCHAR(100) = 'LastModifiedOn'    
,@sortOrder VARCHAR(10) = ''    
,@searchText VARCHAR(250) = '' 
,@OrganizationId int=0
,@EContentId int=0
as
BEGIN
SET NOCOUNT ON  
SET Transaction Isolation Level Read Uncommitted; 


SELECT ec.EContentId,Title,Content,AttachedFileUrl,IsCommon,IsActive,
IsDeleted,cast( '' as varchar(max)) Categories,
cast( '' as varchar(max))  CategoryIds,
cast( '' as varchar(max)) Roles,
cast( '' as varchar(max)) RoleIds,
COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER () AS TotalRecord
into #temp
FROM [org].EducationContents ec
WHERE  isnull(IsDeleted,0)=0 and --isnull(IsActive,0)=1 and
(@EContentId=0 or ec.EContentId=@EContentId)
and (@Organizationid=0 or OrganizationId=@Organizationid)
and     
  (( ISNULL(@searchText, '') <> '' and    
   (    
   content LIKE '%' + @searchText + '%'    
   OR title LIKE '%' + @searchText + '%'    
  
   )    
  )     
  OR ISNULL(@searchText, '') = '')    
ORDER BY (CASE WHEN @sortcolumn = 'title' AND @sortorder = 'asc' THEN title  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'title'   AND @sortorder = 'desc' THEN title  END  ) DESC  ,    
(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN [LastModifiedOn]  END ) DESC    
offset @pagesize * (@pagenumber - 1) ROWS    
FETCH NEXT @pagesize ROWS ONLY;

update t

set Categories=
 
 STUFF ((   SELECT DISTINCT ',' +  RoleName AS [text()]
          
		   from [org].EducationContentCategory c
	      INNER JOIN [org].Roles r on c.CategoryId=r.roleid  and c.EContentId=t.EContentId			 		      
        FOR XML PATH('')),1,1,''),
CategoryIds=
 
 STUFF ((   SELECT DISTINCT ',' +  cast(RoleId as varchar(3)) AS [text()]
          
		   from [org].EducationContentCategory c
	      INNER JOIN [org].Roles r on c.CategoryId=r.roleid  and c.EContentId=t.EContentId			 		      
        FOR XML PATH('')),1,1,'')
,RoleIds=
 
 STUFF ((   SELECT DISTINCT ',' +  cast(AgencyRoleId as varchar(3)) AS [text()]
          
		   from [org].EducationContentRole ecr
	      INNER JOIN [mst].MasterRoles r on ecr.AgencyRoleId=r.roleid  and ecr.EContentId=t.EContentId
        FOR XML PATH('')),1,1,'')
,Roles=
 
 STUFF ((   SELECT DISTINCT ',' +  r.RoleName AS [text()]
          
		   from [org].EducationContentRole ecr
	      INNER JOIN [mst].MasterRoles r on ecr.AgencyRoleId=r.roleid  and ecr.EContentId=t.EContentId			 		      
        FOR XML PATH('')),1,1,'')
from #temp t 
 
select * from #temp ;
drop table #temp ;
END