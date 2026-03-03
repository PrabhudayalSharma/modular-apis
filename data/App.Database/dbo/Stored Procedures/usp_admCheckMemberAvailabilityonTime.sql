CREATE     procedure [dbo].[usp_admCheckMemberAvailabilityonTime]
@ProviderId int,
@OrganizationId int,
@LocationId int=0,
@StartDate datetime2,
@StartTime varchar(10),
@TimeZone varchar(10)='',
@AppointmentId int=0,
@duration int=0
as
Begin
Set Nocount on
Set Transaction Isolation Level Read Uncommitted;

Declare @minTime datetime2,@maxTime datetime2,@groupid int;


select @groupid=groupid from  pat.ClientAppointments where AppointmentId=@AppointmentId;


select @timezone=TimeZone from org.OrgFacilitySetupLocations 
where OrgFacilitySetupLocationsId=@LocationId and OrganizationId=@OrganizationId and isnull(@timezone,'')='';

--select * from @LocationId
--select @StartDate,DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),@StartTime)
set @StartDate= dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),@StartTime),@timezone)

--select @StartDate,DATEPART(dw,@StartDate),@timezone,Convert(varchar(10),@StartDate,101)

select 
@minTime=DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),CAST(CAST(ma.StartTime as TIME) as DATETIME2)),
@maxTime=DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),CAST(CAST(ma.endtime as TIME) as DATETIME2))
from  [org].OrgMemberAvailability ma 
 inner join [org].OrgMemberInfo m  on ma.OrgMemberUserId=m.OrgMemberId and OrgMemberId=@ProviderId
 left join org.OrgFacilitySetupLocations l on ma.LocationId=l.OrgFacilitySetupLocationsId and ma.LocationId=@LocationId 
 and l.IsActive=1 and l.IsDeleted=0
 where ma.dayid= DATEPART(dw,@StartDate) and ma.LocationId=@LocationId  and ma.isAvailable=1;
 
 if(@minTime is null)
 begin
 

 select 
 @minTime=DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),CAST(CAST(ma.StartTime as TIME) as DATETIME2)),
 @maxTime=DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),CAST(CAST(ma.endtime as TIME) as DATETIME2))
 from  [org].OrgMemberAvailability ma 
 inner join [org].OrgMemberInfo m  on ma.OrgMemberUserId=m.OrgMemberId and OrgMemberId=@ProviderId
 left join org.OrgFacilitySetupLocations l on ma.LocationId=l.OrgFacilitySetupLocationsId and ma.LocationId=@LocationId 
 and l.IsActive=1 and l.IsDeleted=0
 where dayid=0 and Convert(varchar(10),ma.date,101)= Convert(varchar(10),@StartDate,101) and ma.LocationId=@LocationId 
 and ma.isAvailable=1;
 select @minTime

 end

 select   DATEADD(minute,s.seriesid,@minTime) AvailabilityDate,cast(1 as bit) isAvailable,cast(null as datetime2) startTime,
 cast(null as datetime2) endTime,cast(0 as int) as groupid,cast(0 as int) as appointmentid  into #availability
 from dbo.Series s where SeriesNo<datediff(minute,@minTime,@maxTime);

delete from  #availability where AvailabilityDate not in(
select AvailabilityDate from  
  #availability where AvailabilityDate>=@StartDate and AvailabilityDate<dateadd(minute,@duration,@StartDate))


update a set isAvailable=0,startTime=apt.StartTime,endTime=apt.endTime,groupid=apt.groupid,
appointmentid=apt.appointmentid from #availability a inner join  pat.ClientAppointments apt on 
Convert(varchar(10),a.AvailabilityDate,101) =Convert(varchar(10),apt.StartDate ,101)
and a.AvailabilityDate>=apt.StartTime and  a.AvailabilityDate<=apt.EndTime and apt.OrgMemberId=@ProviderId
and apt.AppointmentId<> @appointmentId;


delete from #availability where groupid=@groupid;

select dbo.udf_DateTimeWithTimezone(min(startTime)  ,@timezone) StartTime,
dbo.udf_DateTimeWithTimezone(max(endTime)  ,@timezone) 
 EndTime from #availability where isAvailable=0 
group by Convert(varchar(10),AvailabilityDate,101)

drop table #availability;

--select DATEPART(dw,apt.Starttime),  dbo.udf_DateTimeWithTimezone(apt.Starttime ,@timezone ),* from  pat.ClientAppointments apt where orgmemberid=1 


End