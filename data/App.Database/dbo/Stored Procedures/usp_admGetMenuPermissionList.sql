/*  
Author        : Girish S.  
Created Date  :  
Modified Date :  
Purpose       : to get menu ,screen and action list   
Description   : list with or woithout  permissions checkes   
*/  
CREATE     procedure [dbo].[usp_admGetMenuPermissionList]  --1,1,1,1
@Roleid int,  
@IsChkPermission bit=0,  
@UserId int=0,  
@OrganizationId int=0  ,
@IsList bit=0
as  
begin  
Set Nocount on  
Set Transaction Isolation Level Read Uncommitted;  
Declare @AssignRoleid int=@Roleid,@mappedroleid varchar(20),@userroleid int  


--To get the Org features  
if not exists (select top 1 ModuleId from [org].[Permissions]  where OrganizationId=@OrganizationId  
and roleid = @Roleid  and IsActive=1 and IsDeleted=0 )  
Begin  
     
 if (@Roleid>4 )  
 begin  
    set  @IsChkPermission=0
   set @Roleid=1  
 end  
End 
  
if(@IsChkPermission=1)  
begin  
    
  select @userroleid=AssignedRoleId from org.[OrgMemberInfo] where   
  UserId= @UserId and OrganizationId=@OrganizationId ;  
  
    
  
  if(isnull(@userroleid,0) =0)  
  begin  
  set @mappedroleid=cast(@Roleid as varchar(10))  
  end  
  else  
  begin  
  set @mappedroleid=cast(isnull(@userroleid,0) as varchar(10))+',1,'+cast(@Roleid as varchar(10))  
  end  
   
  
end  
else   
begin  

 if (@Roleid>4)  
 begin  
    set @mappedroleid='1,'+cast(@Roleid as varchar(10))--To get the Org features  
	
  
 end  
 else  
 begin  
    set @mappedroleid=cast(@Roleid as varchar(10))  
 end  
 
end  
  
 
--To get the all module,screen and action  
select  distinct m.ModuleId,m.ModuleName,m.ModuleIcon,  
m.NavigationLink ModuleNavigationLink,m.displayOrder MenudisplayOrder,--m.ismenu,  
isnull(s.ScreenId,0) ScreenId,isnull(s.ScreenIcon,'') ScreenIcon,  
isnull(s.NavigationLink,'')  ScreenNavigationLink  
,isnull(s.ScreenName,'') ScreenName,s.DisplayOrder ScreendisplayOrder,  
isnull(s.IsActive,1) ScreenActive,  
isnull(a.ActionId,0) ActionId,isnull(a.ActionName,'')  ActionName,  
a.DisplayOrder ActiondisplayOrder,isnull(a.IsActive,1) ActionActive,  
cast ((case when isnull(s.ScreenId,0)=0 and m.RoleId =4  then 1 else 0 end) as bit) isModuleAccess,  
cast (0 as bit) isScreenAccess,  
cast (0 as bit) isActionAccess,  
case when m.RoleId =1 and isnull(@userroleid ,0)>0 then  @userroleid else m.RoleId end RoleId,  
m.ismenu , cast(0 as int) PermissionId 
into #tmpModulescreenaction  
from mst.MasterModuleType m  
inner join dbo.SplitString(@mappedroleid,',') r on m.RoleId=r.Item  
left join mst.MasterScreenPermission s on m.moduleid=s.ModuleId   
and m.RoleId=s.RoleId   
and m.IsDeleted=0 and m.IsActive=1  
left join mst.MasterActionPermission a on s.moduleid=a.ModuleId  
and s.RoleId=a.RoleId and s.ScreenId=a.ScreenId  
 where   m.IsDeleted=0 and m.IsActive=1 and  m.RoleId>0  
 and ((@isChkPermission=1 and isnull(s.IsDeleted,0)=0 and isnull(s.IsActive,1)=1  
 and isnull(a.IsDeleted,0)=0 and isnull(a.IsActive,1)=1)  
 or @isChkPermission=0  
 )   
order by m.displayOrder,s.DisplayOrder,a.DisplayOrder;  
  
  
  
  if(@IsChkPermission=0)  
   begin  
     if (@AssignRoleid>4 )  
     begin  
      --Delete already assigned modules/screen/actions  
       delete t from #tmpModulescreenaction t inner join mst.MasterModuleType m  
    on t.Modulename=m.Modulename and m.RoleId in(2,3);  
   end     
   end  
  
  
if (@IsChkPermission=1)  
begin
 update t set 
 isModuleAccess= p.isModuleAccess ,  
 isScreenAccess =  p.isScreenAccess,  
 isActionAccess =  p.permission 
 ,PermissionId = P.PermissionId
 from #tmpModulescreenaction t  
 inner join [org].[Permissions]  p 
 on  t.ModuleId=p.Moduleid and p.roleid=t.Roleid and isnull(p.ScreenId,0)=isnull(t.ScreenId,0) 
 and isnull(p.ActionId,0)=isnull(t.ActionId,0)
 and p.OrganizationId=  @OrganizationId  ; 

 select distinct * from #tmpModulescreenaction where 
 ((@IsChkPermission=1 and @IsList=0 and isModuleAccess=1 )
   or @IsList=1)
 order by MenudisplayOrder,ScreendisplayOrder,ActiondisplayOrder;  
  
end  
else  
begin  
 select distinct * from #tmpModulescreenaction   
 order by MenudisplayOrder,ScreendisplayOrder,ActiondisplayOrder;  
end  
  
  
drop table #tmpModulescreenaction  
end