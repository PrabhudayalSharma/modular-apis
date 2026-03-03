Create   procedure dbo.usp_ecm_GetEducationContentListById
@UserId int
, @pageNumber INT   =1 
,@pageSize INT    =10
,@sortColumn VARCHAR(100) = 'LastModifiedOn'    
,@sortOrder VARCHAR(10) = ''    
,@searchText VARCHAR(250) = '' 
,@OrganizationId int=0
,@EContentId int=0

as
Begin
SET NOCOUNT ON  ;
SET Transaction Isolation Level Read Uncommitted;

Declare @tempEContent table
(
EContentId int
)

Declare @roleid int=0,@agencyroleid int=0

select  @roleid= roleid from [org].[User] where userid=@UserId;

if (@roleid=2 or @roleid=3)
Begin
select @agencyroleid= mci.Role from [org].OrgMemberInfo m inner join   [org].OrgMemberContactInfo  mci
on m.OrgMemberId=mci.OrgMemberId where m.userid=@UserId and m.isdeleted=0;

insert into @tempEContent
select distinct EContentId from [org].EducationContentRole where AgencyRoleId=@agencyroleid


insert into @tempEContent
select distinct cc.EContentId from [org].EducationContentCategory cc inner join  @tempEContent  cr
on cc.EContentId=cr.EContentId
and categoryid=@roleid 

insert into @tempEContent
select distinct cc.EContentId from [org].EducationContentCategory cc left join [org].EducationContentRole  cr
on cc.EContentId=cr.EContentId
where cr.EContentId is null 
union 
select distinct EContentId from [org].EducationContents where IsDeleted=0 and IsCommon=1
 
End
Else
Begin
insert into @tempEContent
select distinct EContentId from [org].EducationContentCategory where categoryid=@roleid 
union 
select distinct EContentId from [org].EducationContents where IsDeleted=0 and IsCommon=1
End

SELECT 
ec.EContentId,Title,Content,AttachedFileUrl,IsCommon,IsActive,
IsDeleted,cast( '' as varchar(max)) Categories,
cast( '' as varchar(max))  CategoryIds,
cast( '' as varchar(max)) Roles,
cast( '' as varchar(max)) RoleIds,
COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER () AS TotalRecord
into #temp
FROM [org].EducationContents ec inner join  @tempEContent t on ec.EContentId=t.EContentId
WHERE  isnull(IsDeleted,0)=0  --isnull(IsActive,0)=1 and
and coalesce(Content,AttachedFileUrl) is not null
and  (@EContentId=0 or ec.EContentId=@EContentId)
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

--update t

--set Categories=
 
-- STUFF ((   SELECT DISTINCT ',' +  RoleName AS [text()]
          
--		   from [org].EducationContentCategory c
--	      INNER JOIN [org].Roles r on c.CategoryId=r.roleid  and c.EContentId=t.EContentId			 		      
--        FOR XML PATH('')),1,1,''),
--CategoryIds=
 
-- STUFF ((   SELECT DISTINCT ',' +  cast(RoleId as varchar(3)) AS [text()]
          
--		   from [org].EducationContentCategory c
--	      INNER JOIN [org].Roles r on c.CategoryId=r.roleid  and c.EContentId=t.EContentId			 		      
--        FOR XML PATH('')),1,1,'')
--,RoleIds=
 
-- STUFF ((   SELECT DISTINCT ',' +  cast(AgencyRoleId as varchar(3)) AS [text()]
          
--		   from [org].EducationContentRole ecr
--	      INNER JOIN [mst].MasterRoles r on ecr.AgencyRoleId=r.roleid  and ecr.EContentId=t.EContentId
--        FOR XML PATH('')),1,1,'')
--,Roles=
 
-- STUFF ((   SELECT DISTINCT ',' +  r.RoleName AS [text()]
          
--		   from [org].EducationContentRole ecr
--	      INNER JOIN [mst].MasterRoles r on ecr.AgencyRoleId=r.roleid  and ecr.EContentId=t.EContentId			 		      
--        FOR XML PATH('')),1,1,'')
--from #temp t 
 
select * from #temp ;
drop table #temp ;

End