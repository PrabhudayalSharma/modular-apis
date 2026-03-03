CREATE   procedure [dbo].[usp_getAppointmentFilterList]
@UserId int,
@OrganizationId int
as
begin
Set Nocount on  
Set Transaction Isolation Level Read Uncommitted;

declare @OrgMemberId int,@RoleId int,@isAll bit =0,@assignRoleId int

select  @RoleId=roleid from [org].[User] where userid=@userid
select @OrgMemberId=OrgMemberId,@assignRoleId=AssignedRoleId from  org.OrgMemberInfo where userid=  @userid

set @assignRoleId=isnull(@assignRoleId,-1);

set @isAll=(
select top 1 cast(1 as bit) from org.roles r inner join 
string_split('Agency,AccountOwner,AdministratorAccess,Scheduler,Supervisor,PracticeManager',',') t
on r.CodeKey=t.value and (r.RoleId=@RoleId or  r.roleid=@assignRoleId));

set  @isAll=isnull(@isAll,0)

SELECT distinct  c.clientid Id,isnull(firstname,'')+space(1)+ isnull(MiddleInitail,'') +space(1)+ isnull(lastname,'') as Name 
FROM VW_ClientInfo c left join pat.ClientAppointments apt
on c.clientid=apt.clientid and c.OrganizationId=@OrganizationId
where   c.OrganizationId=@OrganizationId and
 c.isactive=1 and c.isdeleted=0 and
 apt.isactive=1 and apt.isdeleted=0 and
((apt.OrgMemberId=@OrgMemberId and @isAll=0) or @isAll=1);


SELECT distinct  c.OrgMemberId Id,isnull(firstname,'')+space(1)+ isnull(MiddleName,'') +space(1)+ isnull(lastname,'') as Name 
FROM org.OrgMemberInfo c left join pat.ClientAppointments apt
on c.OrgMemberId=apt.OrgMemberId and c.OrganizationId=@OrganizationId
where   c.OrganizationId=@OrganizationId and
--c.isactive=1 and c.isdeleted=0 and
apt.isactive=1 and apt.isdeleted=0 and
 ((apt.OrgMemberId=@OrgMemberId and @isAll=0) or @isAll=1)
 union
 SELECT distinct  c.OrgMemberId Id,isnull(firstname,'')+space(1)+ isnull(MiddleName,'') +space(1)+ isnull(lastname,'') as Name 
FROM org.OrgMemberInfo c left join [org].OrgMemberAvailability apt
on c.OrgMemberId=apt.OrgMemberUserId and c.OrganizationId=@OrganizationId
inner join org.OrgFacilitySetupLocations l on c.OrganizationId=l.OrganizationId and c.OrganizationId=1
and l.OrgFacilitySetupLocationsId=apt.LocationID and l.isdeleted=0 and l.isactive=1
where   c.OrganizationId=@OrganizationId and apt.isavailable=1 and  apt.isdeleted=0 and  apt.isactive=1 and
--c.isactive=1 and c.isdeleted=0 and
apt.isactive=1 and apt.isdeleted=0 and
 ((apt.OrgMemberUserId=@OrgMemberId and @isAll=0) or @isAll=1) 
 ;


 --select * from pat.ClientAppointments where isactive=1 and isdeleted=0 


SELECT distinct  l.OrgFacilitySetupLocationsId Id,LocationName Name 
FROM org.OrgMemberInfo c 
inner join org.OrgFacilitySetupLocations l on c.OrganizationId=l.OrganizationId and c.OrganizationId=@OrganizationId
and l.isactive=1 and l.isdeleted=0 
and c.isactive=1 and c.isdeleted=0 
left join pat.ClientAppointments apt
on c.OrgMemberId=apt.OrgMemberId  and l.OrgFacilitySetupLocationsId=apt.LocationID
where  ((apt.OrgMemberId=@OrgMemberId and @isAll=0) or @isAll=1);



end