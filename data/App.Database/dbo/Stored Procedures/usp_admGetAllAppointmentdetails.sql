/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to get client list
Description   : dbo.usp_admGetAllAppointmentdetails @OrganizationId=1,
				--@startdate='09/23/2024',@Enddate='09/26/2024',
				--@MemberId=1,
				--@LocationId=1,
				--@appointmentTypeId=30
				@AppointmentId=670
*/

CREATE    procedure [dbo].[usp_admGetAllAppointmentdetails]
  @OrganizationId INT,  
  --@PageSize INT = 10,    
  --@PageNumber INT = 1,    
  --@SearchText Varchar(50) = '',  
  @Startdate datetime2=null,  
  @Enddate datetime2=null,
  @MemberId int=0,
  @LocationId int=0,
  @AppointmentTypeId int =0,
  @AppointmentId int =0
as
begin
Set Nocount On
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;



select  
r.OrgMemberId,
r.ClientId as ClientId,  
r.AppointmentId , 
 dbo.udf_DateTimeWithTimezone(r.StartDate ,isnull(l.timezone,'pst') )StartDate,
 dbo.udf_DateTimeWithTimezone(r.StartTime ,isnull(l.timezone,'pst') )StartTime,
    dbo.udf_DateTimeWithTimezone(r.EndTime ,isnull(l.timezone,'pst') ) EndTime ,
r.LocationID,  
r.ClientId PatientId,  
r.AppointmentTypeId,  
null StaffId,  
r.ColorID,  
r.Notes,  
r.IsActive,  
r.isNonPatient,  
r.Fees,  
r.isRecurring,  
r.ServiceUnit, 
p.modifier,
r.RecurringAppointmentId,  
r.isPrimeToBill,  
r.isCheckIn,  
r.CheckInTime,  
mr.ColorCode,
r.OrganizationId,
r.chooseroom choosingRoom,
p.ProcedureId+space(1)+Description  AppointmentTypeName,
Datediff(MINUTE,  r.StartTime,r.EndTime)  duration,
isnull(firstname,'')+space(1)+ isnull(MiddleName,'') +space(1)+ isnull(lastname,'') clinician,
isnull(r.GroupId,0) GroupId,r.CreatedOn,
isnull(l.timezone,'pst') timezone,
r.StatusId,
case when r.StatusId=1 then 'Completed'
when r.StatusId=0 then 'In Progress'
else 'Pending' end status
into #ClientAppointments
from pat.ClientAppointments (NOLOCK) r   
left join org.OrgFacilitySetupLocations  l on r.LocationID=l.OrgFacilitySetupLocationsId
left join mst.MasterColors (NOLOCK) mr on r.ColorId= mr.ColorID and mr.IsActive=1 and mr.IsDeleted=0 and r.OrganizationId=@OrganizationId  
left join org.[Procedure] (NOLOCK) p on p.ProcedureAppointmentId=r.AppointmentTypeId 
left join  org.OrgMemberInfo mi on mi.OrgMemberId=r.OrgMemberId 
Where  isnull(r.GroupId,0)=0  
and
(
(r.StartDate >=dbo.udf_GetUtcDateTimeByTimezone(@StartDate, isnull(l.timezone,'pst')) 
and r.StartDate <=dbo.udf_GetUtcDateTimeByTimezone(@Enddate, isnull(l.timezone,'pst')) )
or 
@StartDate is null and   @Enddate is null
)
and ((@AppointmentId=0  and   r.IsActive=1   and r.IsDeleted=0 ) or AppointmentId=@AppointmentId)
and (@MemberId=0 or  r.OrgMemberId=@MemberId)
and (@LocationId=0 or  r.LocationID=@LocationId)
and (@AppointmentTypeId=0 or   r.AppointmentTypeId=@AppointmentTypeId)
union
select  
r.OrgMemberId,
r.ClientId as ClientId,  
r.AppointmentId , 
 dbo.udf_DateTimeWithTimezone(r.StartDate ,isnull(l.timezone,'pst') )StartDate,
 dbo.udf_DateTimeWithTimezone(r.StartTime ,isnull(l.timezone,'pst') )StartTime,
    dbo.udf_DateTimeWithTimezone(r.EndTime ,isnull(l.timezone,'pst') ) EndTime ,
r.LocationID,  
r.ClientId PatientId,  
r.AppointmentTypeId,  
null StaffId,  
r.ColorID,  
r.Notes,  
r.IsActive,  
r.isNonPatient,  
r.Fees,  
r.isRecurring,  
r.ServiceUnit, 
p.modifier,
r.RecurringAppointmentId,  
r.isPrimeToBill,  
r.isCheckIn,  
r.CheckInTime,  
mr.ColorCode,
r.OrganizationId,
r.chooseroom choosingRoom,
p.ProcedureId+space(1)+Description  AppointmentTypeName,
Datediff(MINUTE,  r.StartTime,r.EndTime)  duration,
isnull(firstname,'')+space(1)+ isnull(MiddleName,'') +space(1)+ isnull(lastname,'') clinician,
isnull(r.GroupId,0) GroupId,r.CreatedOn,
isnull(l.timezone,'pst') timezone, 
r.StatusId,
case when r.StatusId=1 then 'Completed'
when r.StatusId=0 then 'In Progress'
else 'Pending' end status
--into #ClientAppointments
from pat.ClientAppointments (NOLOCK) r   
CROSS APPLY (
select GroupId,StartDate,min(AppointmentId) minAppointmentId from pat.ClientAppointments apt  (NOLOCK)
where isnull(GroupId,0)<>0 and  r.StartDate=apt.StartDate
and r.OrgMemberId=apt.OrgMemberId and r.OrganizationId=apt.OrganizationId and r.LocationID=apt.LocationID
and r.GroupId=apt.GroupId  and ((@AppointmentId=0  and r.IsActive=1 and r.IsDeleted=0 ) or AppointmentId=@AppointmentId)
group by GroupId,StartDate having  min(AppointmentId)=r.AppointmentId	
) g 
left join org.OrgFacilitySetupLocations  l on r.LocationID=l.OrgFacilitySetupLocationsId
left join mst.MasterColors (NOLOCK) mr on r.ColorId= mr.ColorID and mr.IsActive=1 and mr.IsDeleted=0 and r.OrganizationId=@OrganizationId  
left join org.[Procedure] (NOLOCK) p on p.ProcedureAppointmentId=r.AppointmentTypeId 
left join  org.OrgMemberInfo mi on mi.OrgMemberId=r.OrgMemberId 
Where  isnull(r.GroupId,0)<>0 --and   r.IsActive=1   and r.IsDeleted=0   
and
(
(r.StartDate >=dbo.udf_GetUtcDateTimeByTimezone(@StartDate, isnull(l.timezone,'pst')) 
and r.StartDate <=dbo.udf_GetUtcDateTimeByTimezone(@Enddate, isnull(l.timezone,'pst')) )
or 
@StartDate is null and   @Enddate is null
)
and ((@AppointmentId=0  and r.IsActive=1 and r.IsDeleted=0 ) or AppointmentId=@AppointmentId)
and (@MemberId=0 or  r.OrgMemberId=@MemberId)
and (@LocationId=0 or  r.LocationID=@LocationId)
and (@AppointmentTypeId=0 or   r.AppointmentTypeId=@AppointmentTypeId)

ORDER BY r.CreatedOn desc  

select * from  #ClientAppointments;
----------------------------------------- This data set fetch patient details based on the organsionId----------------------------------------------  
--Select   distinct
--n.ClientId,  
--isnull(dbo.udf_DecryptText(guid,n.FirstName),'') as FirstName,  
--isnull(dbo.udf_DecryptText(guid,n.LastName),'') as LastName,  
--isnull(dbo.udf_DecryptText(guid,n.PreferredName),'')as PreferredName ,  
--isnull(dbo.udf_DecryptText(guid,n.MiddleInitail),'') as MiddleInitail,  
--isnull(dbo.udf_DecryptText(guid,n.MRN),'') MRN,  
--n.ImageUrl,  
--(Select Top 1 Phone from pat.ClientContactInfo where ClientId=ag.ClientId) AS Phone  
--from pat.ClientInfo (NOLOCK) n   
--inner join #ClientAppointments ag on n.ClientId=ag.ClientId and ag.OrganizationId=@OrganizationId  
--where ag.OrganizationId=@OrganizationId   

select distinct n.ClientId,FirstName,MiddleInitail,LastName,PreferredName,MRN,ImageUrl, isnull(c.phone,'') phone from vw_clientinfo n
inner join #ClientAppointments ag on n.ClientId=ag.ClientId and ag.OrganizationId=@OrganizationId  
OUTER APPLY (select * from  VW_ClientContactInfo v where  v.ClientId=n.ClientId) c
where ag.OrganizationId=@OrganizationId   

  

-------------------------------this data set will fetch recurring Appointmnets  details Based on the organizationID---------------------------------------------        
select   distinct
ar.RecurringAppointmentId,
ar.RecurringScheduleId,  
ar.WeekDayNames,  
ar.IsOneDay,  
ar.OnTheDay,  
ar.OnTheFirst_Second,  
ar.OnTheMon_Tue,  
ar.OnTheJan_Feb,  
ar.Indefinite,  
ar.EndOnDate,  
ar.endoccurence ,
ar.MaxNoOfAppt,
RepeatEvery
from pat.RecurringAppointment  ar  
inner join #ClientAppointments ca on ca.RecurringAppointmentId=ar.RecurringAppointmentId


select  distinct p.procedureId + ' ' + p.description appointmentType,   t.appointmentTypeId,    t.modifierId,    t.fees,       t.appointmentTypeInfoId from org.AppointmentTypeInfo t
inner join #ClientAppointments ca 
on t.appointmentid=ca.appointmentid and t.AppointmentTypeId<>ca.AppointmentTypeId
inner join  org.[procedure] p  on p.ProcedureAppointmentId=t.appointmentTypeId 

                                                 
Drop table  if exists #ClientAppointments             

end