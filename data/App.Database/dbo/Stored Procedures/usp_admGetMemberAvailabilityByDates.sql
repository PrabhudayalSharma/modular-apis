CREATE   procedure [dbo].[usp_admGetMemberAvailabilityByDates]
@staffIds varchar(2000),
@OrganizationId int,
@LocationId int=0,
@StartDate datetime2,
@EndDate datetime2,
@timezone varchar(10)=''
as
Begin
Set Nocount on
Set Transaction Isolation Level Read Uncommitted;
select @timezone =timezone from org.OrgFacilitySetupLocations
where (OrgFacilitySetupLocationsId =@LocationId or @LocationId=0) and isnull(@timezone,'')=''

set @timezone=isnull(@timezone,'pst')

select 
m.firstname+space(1)+m.lastname StaffName,
 ma.OrgMemberAvailabilityId,
ma.OrgMemberUserId ,
DayId,
    dbo.udf_DateTimeWithTimezone(ma.StartTime ,isnull((case when @timezone<>''  then @timezone else  l.timezone end),'pst') )StartTime,
    dbo.udf_DateTimeWithTimezone(ma.EndTime ,isnull((case when @timezone<>''  then @timezone else  l.timezone end),'pst') ) EndTime ,
ReasonId ,
   LocationId ,
  isnull(l.LocationName,'') Location,
   dbo.udf_DateTimeWithTimezone(Date ,isnull((case when @timezone<>''  then @timezone else  l.timezone end),'pst') )  Date,
Duration ,
 isAvailable,
 @OrganizationId OrganizationId into #availability
 from [org].OrgMemberAvailability ma
 inner join dbo.SplitString(@staffIds,',') t on t.item=ma.OrgMemberUserId 
 inner join [org].OrgMemberInfo m  on t.item=m.OrgMemberId
 left join org.OrgFacilitySetupLocations l on ma.LocationId=l.OrgFacilitySetupLocationsId
 and l.IsActive=1 and l.IsDeleted=0
 where  
 --ma.Date >=@StartDate and  ma.Date<=@EndDate and
  ma.isactive=1 and ma.isdeleted=0
 and (ma.LocationId =@LocationId or @LocationId=0)
 order by dayid,isAvailable ;

 WITH ListDates(AvailbiityDate,[DayId]) AS 
(    SELECT @StartDate AS DATE, DATEPART(dw,@StartDate)  --datename(dw,@StartDate) 
    UNION ALL
    SELECT DATEADD(DAY,1,AvailbiityDate),DATEPART(dw,DATEADD(DAY,1,AvailbiityDate)) 
    FROM ListDates 
    WHERE AvailbiityDate < @EndDate)
------SELECT AvailbiityDate,[DayId] FROM ListDates;
------ CAST(CAST(AvailbiityDate as DATE) AS DATETIME) + CAST(CAST(EndTime as TIME) as DATETIME)
select  StaffName,
OrgMemberAvailabilityId,
OrgMemberUserId ,
t.DayId,
DATEADD(dd,DATEDIFF(dd,'1900',AvailbiityDate),CAST(CAST(StartTime as TIME) as DATETIME2))  StartTime,
DATEADD(dd,DATEDIFF(dd,'1900',AvailbiityDate),CAST(CAST(EndTime as TIME) as DATETIME2))   EndTime ,
ReasonId ,
   LocationId ,
  [Location],
 AvailbiityDate [Date],
Duration ,
 isAvailable,
 @OrganizationId OrganizationId ,'DayAvailability' type , datename(dw,AvailbiityDate) [DayName] 
 from #availability t inner join  ListDates ld
on t.DayId=ld.DayId and  t.dayid>0
union
select *, 'Availability' type ,datename(dw,date) [DayName] 
from #availability where dayid=0 and isAvailable=1 
and date>=@StartDate and date<=@endDate
union
select  StaffName,
OrgMemberAvailabilityId,
OrgMemberUserId ,
t.DayId,
DATEADD(dd,DATEDIFF(dd,'1900',AvailbiityDate),CAST(CAST(StartTime as TIME) as DATETIME2))  StartTime,
DATEADD(dd,DATEDIFF(dd,'1900',AvailbiityDate),CAST(CAST(EndTime as TIME) as DATETIME2))   EndTime ,
ReasonId ,
   LocationId ,
  [Location],
 AvailbiityDate [Date],
Duration ,
 isAvailable,
 @OrganizationId OrganizationId ,'UnAvailability' type , datename(dw,AvailbiityDate) [DayName] 
 from #availability t inner join  ListDates ld
on convert(datetime2,FORMAT( t.StartTime,'MM-dd-yyyy'))<=
convert(datetime2,FORMAT( ld.AvailbiityDate,'MM-dd-yyyy'))
and 
convert(datetime2,FORMAT( t.endtime,'MM-dd-yyyy'))>=
convert(datetime2,FORMAT( ld.AvailbiityDate,'MM-dd-yyyy'))
and  t.dayid=0 and isAvailable=0
order by OrgMemberUserId,type,  Date,dayid,isAvailable ;




 --select * from #availability  a inner join dbo.Series s 
 --on datediff(dd,a.startime ,b.endtime)<=s.SeriesId
 --where isAvailable=0

 drop table #availability;



End