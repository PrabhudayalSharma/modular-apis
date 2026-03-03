CREATE   procedure [dbo].[usp_admGetMemberAvailabilityByDateTime]
@MemberId int,
@OrganizationId int,
@LocationId int=0,
@Date datetime2,
@StartTime varchar(20),
@EndTime varchar(20),
@timezone varchar(10)=null
as
Begin
Set Nocount on
Set Transaction Isolation Level Read Uncommitted;
Declare @startdate datetime2 ,@enddate datetime2
select @timezone =timezone from org.OrgFacilitySetupLocations where (OrgFacilitySetupLocationsId =@LocationId or @LocationId=0)
and isnull(@timezone,'')<>'' ;

set @timezone=isnull(@timezone,'pst');

set @startdate= dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@Date),@StartTime),@timezone) ;
set @enddate= dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@Date),@EndTime),@timezone); 
set @Date= dbo.udf_GetUtcDateTimeByTimezone(@Date,@timezone);


select 
ma.OrgMemberAvailabilityId,
ma.OrgMemberUserId ,
DayId,
    dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,StartTime,@Date),StartTime) , @timezone  )StartTime,
    dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
	then dateadd(dd,1,@date) else @date end)),EndTime) ,@timezone) EndTime ,
ReasonId ,
   LocationId ,
   dbo.udf_DateTimeWithTimezone(Date , @timezone )   Date,
Duration ,
 isAvailable,
 @OrganizationId OrganizationId into #availability from [org].OrgMemberAvailability ma 
 where  ma.OrgMemberUserId=@MemberId and
  ma.isactive=1 and ma.isdeleted=0 and ma.isAvailable=1
 and (ma.LocationId =@LocationId or @LocationId=0)
 and ( ma.dayid>0 and ma.dayid= DATEPART(dw,@Date )
and DATEADD(dd,DATEDIFF(dd,StartTime,@Date),StartTime)<=@startdate
 and (DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
	then dateadd(dd,1,@date) else @date end)),EndTime))>=@enddate
 )
 union
 select ma.OrgMemberAvailabilityId,
ma.OrgMemberUserId ,
DATEPART(dw,dbo.udf_DateTimeWithTimezone(ma.StartTime , @timezone  )) DayId,
    dbo.udf_DateTimeWithTimezone(ma.StartTime , @timezone  )StartTime,
    dbo.udf_DateTimeWithTimezone(ma.EndTime ,@timezone) EndTime ,
ReasonId ,
   LocationId ,
   dbo.udf_DateTimeWithTimezone(Date , @timezone )   Date,
Duration ,
 isAvailable,
 @OrganizationId OrganizationId from [org].OrgMemberAvailability ma 
 where  ma.OrgMemberUserId=@MemberId and
  ma.isactive=1 and ma.isdeleted=0 and ma.isAvailable=1
 and (ma.LocationId =@LocationId or @LocationId=0)
 and ( ma.dayid=0 
 and StartTime<=@startdate
 and EndTime>=@enddate
 )
 order by dayid,isAvailable ;

 --select * from #availability order by dayid,isAvailable

 if exists(select top 1 * from #availability )
 begin
 
		select DATEADD(dd,DATEDIFF(dd,'1900',@Date),@StartTime) StartTime,
			DATEADD(dd,DATEDIFF(dd,'1900',@Date),@EndTime) EndTime,
			OrgMemberUserId,LocationId	
			into #unavail from (
		select    
		DATEADD(dd,DATEDIFF(dd,StartTime,Dateadd(dd,s.SeriesId-1,StartTime)),StartTime) StartTime,
		case when DATEADD(dd,DATEDIFF(dd,StartTime,Dateadd(dd,s.SeriesId-1,StartTime)),StartTime)
		>DATEADD(dd,DATEDIFF(dd,EndTime,Dateadd(dd,s.SeriesId-1,StartTime)),EndTime)
		then
		DATEADD(dd,DATEDIFF(dd,EndTime,Dateadd(dd,s.SeriesId,StartTime)),EndTime)
		else 
		DATEADD(dd,DATEDIFF(dd,EndTime,Dateadd(dd,s.SeriesId-1,StartTime)),EndTime)
		end
		EndTime,
		m.StartTime oStartTime,m.EndTime oEndTime,m.OrgMemberUserId,m.LocationId
		from dbo.series s cross join [org].OrgMemberAvailability m 
		where   m.isAvailable=0 and m.dayid=0 and  datediff(dd,m.StartTime,m.EndTime)+1>=s.SeriesId and m.OrgMemberUserId=@MemberId
		)
		unavail
		where StartTime<=@startdate and  endTime>=@enddate;

		delete  a from #availability a inner join #unavail u
		 on a.LocationId=u.LocationId and a.OrgMemberUserId=u.OrgMemberUserId
		 and ((a.StartTime<=u.StartTime  and a.EndTime>u.StartTime)
		 or (a.StartTime<u.EndTime  and a.EndTime>=u.EndTime))

 end
 





select * from #availability order by dayid,isAvailable

--select DATEPART(dw,@Date ),
--    dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,StartTime,@Date),StartTime) , @timezone  )StartTime,
--    dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
--	then dateadd(dd,1,@date) else @date end)),EndTime) ,@timezone) EndTime ,

--* from [org].OrgMemberAvailability where OrgMemberUserId=@MemberId

drop table if exists #availability ;
drop table if exists #unavail ;
end