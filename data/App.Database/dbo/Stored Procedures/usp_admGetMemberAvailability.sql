CREATE   procedure [dbo].[usp_admGetMemberAvailability]
@MemberUserId int,
@OrganizationId int,
@LocationId int=0,
@isAvailable bit=null
as
begin
Set Nocount on
Set Transaction Isolation Level Read Uncommitted;

declare @mintime varchar(50), @maxtime varchar(50),@timezone varchar(100),@location varchar(100)

select @mintime=StartTime,@maxtime=EndTime,@timezone=timezone,@location=LocationName 
from org.OrgFacilitySetupLocations where OrgFacilitySetupLocationsId=@LocationId and OrganizationId=@OrganizationId

select  @mintime= FORMAT(CAST(@mintime AS dateTIME) ,'hh:mm tt'),
 @maxtime= FORMAT(CAST(@maxtime AS dateTIME) ,'hh:mm tt');


select 
 cast(OrgMemberAvailabilityId as int) OrgMemberAvailabilityId,
OrgMemberUserId ,
DayId,
   FORMAT( dbo.udf_DateTimeWithTimezone(m.StartTime ,isnull(@timezone,'pst') ),'hh:mm tt')StartTime,
     FORMAT( dbo.udf_DateTimeWithTimezone(m.EndTime ,isnull(@timezone,'pst') ),'hh:mm tt') EndTime ,
ReasonId ,
   LocationId ,
    FORMAT(dbo.udf_DateTimeWithTimezone(Date,isnull(@timezone,'pst')),'MM/dd/yyyy') [Date],
	case when dayid=0 then 
	FORMAT(dbo.udf_DateTimeWithTimezone(m.EndTime,isnull(@timezone,'pst')),'MM/dd/yyyy') 
	else null end
	[EndDate],
Duration ,
 isAvailable,
 @OrganizationId OrganizationId,
 case when dayid>0 then 'DayAvailability' else 
 case when isAvailable=1 then 'Availability' else 'UnAvailability' end  
 end as type,
DENSE_RANK() OVER   
    (PARTITION BY dayid,isAvailable ORDER BY OrgMemberAvailabilityId aSC) AS ArrayNo	
	into #temp
 from [org].OrgMemberAvailability m 
 --left join org.OrgFacilitySetupLocations l
 --on m.LocationId=l.OrgFacilitySetupLocationsId
 where OrgMemberUserId= @MemberUserId
 and m.isactive=1 and m.isdeleted=0
 and (m.LocationId =@LocationId or @LocationId=0)
 and (m.isAvailable=@isAvailable or @isAvailable is null)
 order by dayid,isAvailable ; 


 select * into #series from 
 ( 
 (select seriesId as ArrayNo from dbo.Series where seriesid 
 in(select max(arrayNo) arrayNo from #temp where DayId>0  union select 1 arrayNo )
 ) s
 cross join
  (select seriesId as dayid,cast(1 as bit) isAvailable from dbo.Series where seriesid<=7) t
  );


 
  if not exists (select * from  #temp where dayid=0 and isAvailable=1)
  begin
    insert into #temp(OrgMemberUserId,dayid,ArrayNo,isAvailable,duration,type)
	select 0,0,1,1,0,'Availability'
	
  end
   if not exists (select * from  #temp where dayid=0 and isAvailable=0)
  begin
    insert into #temp(OrgMemberUserId,dayid,ArrayNo,isAvailable,duration,type)
		select 0,0,1,0,0,'UnAvailability'
  end


     select  distinct   isnull(orgMemberAvailabilityId,0) orgMemberAvailabilityId,
    isnull(orgMemberUserId,@MemberUserId) orgMemberUserId,
     isnull(organizationId,@organizationId) organizationId,
      @location  location,
    isnull(t.dayId,s.dayId)  dayId,
   case when  startTime=endTime then null else startTime end startTime,
   case when  startTime=endTime then null else endTime end    endTime,
    reasonId,
    isnull(locationId,@locationId) locationId,
    date,
	t.EndDate,
    duration,
    isnull(t.isAvailable,s.isAvailable) isAvailable,
    isnull(type,'DayAvailability') type,    
    isnull(t.arrayNo,s.arrayNo) arrayNo, isnull(@mintime,'00:00 AM') mintime,
	isnull(@maxtime,'00:00 AM')  maxtime 
	into #final
	from  #series s full join #temp t
  on s.ArrayNo=t.ArrayNo and s.dayid=t.DayId
  where ( @isAvailable is null or isnull(t.isAvailable,s.isAvailable)=@isAvailable)
  order by arrayNo,dayid
  ;

  update f1 set  f1.mintime=isnull(f2.endtime,f2.mintime) from #final f1 inner join #final f2
  on f1.dayid=f2.dayId and f1.dayid>0
  and f1.arrayNo=f2.arrayNo+1;


 select case when dayid=1 then 'Sunday'
  when dayid=2 then 'Monday'
  when dayid=3 then 'Tuesday'
  when dayid=4 then 'Wednesday'
  when dayid=5 then 'Thursday'
  when dayid=6 then 'Friday'
   when dayid=7 then 'Saturday'
   else '' end [DayName],* from #final  order by arrayNo,dayid;


   drop table if exists #final
  drop table if exists  #series;
  drop table if exists #temp;
end