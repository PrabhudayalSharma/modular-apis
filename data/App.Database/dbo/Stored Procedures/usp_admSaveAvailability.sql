
CREATE    procedure  [dbo].[usp_admSaveAvailability]
@MemberUserId int,
@OrganizationId int,
@LocationId int,
@DayJson nvarchar(max),
@AvailabilityJson nvarchar(max),
@NonAvailabilityJson nvarchar(max),
@UserId int,
@IpAddress NVARCHAR(200)=''
as
begin
Set Nocount On
Declare @currentdate datetime2=getutcdate();
Declare @timezone varchar(10)='pst';

Declare @tablename varchar(200)='[org].[OrgMemberAvailability]',
@Screen varchar(200)='Availability',
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='',
@uniquekey NVARCHAR(200)='OrgMemberAvailabilityId';

BEGIN TRY
BEGIN TRANSACTION;
BEGIN
select @timezone=TimeZone from org.OrgFacilitySetupLocations 
where OrgFacilitySetupLocationsId=@LocationId and OrganizationId=@OrganizationId;

declare @temp table 
(
OrgMemberId int,
IsClinicalMember bit

)

insert into @temp
select top 1 OrgMemberId,IsClinicalMember from org.OrgMemberInfo where OrgMemberId=@MemberUserId
and OrganizationId=@OrganizationId;

select @Screen=case when IsClinicalMember=1 then 'Member Availability' else 'Staff Availability' end from @temp

if not exists(
select top 1 OrgMemberId from @temp
)
begin
 select 403 as Status , 'Member not found.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;
 ROLLBack Transaction
 return		  
end


select *,@MemberUserId OrgMemberUserId  into #tempAvailabilty from (
SELECT OrgMemberAvailabilityId ,
       DayId ,
       dbo.udf_GetUtcDateTimeByTimezone(DATEADD(dd,DATEDIFF(dd,'1900',@currentdate),StartTime),@timezone)  StartTime ,
      dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@currentdate),EndTime),@timezone)  EndTime ,
       ReasonId ,
       LocationId ,
      1 isAvailable ,null Date,
	   null endDate ,
	  Duration 
FROM OPENJSON(@DayJson) 
WITH ( OrgMemberAvailabilityId int,
       DayId int,
       StartTime datetime2,
       EndTime datetime2,
       ReasonId int,
       LocationId int,
       isAvailable bit  ,
	   Duration varchar(10)) as dayAvail
union
SELECT OrgMemberAvailabilityId ,
       DayId ,
       dbo.udf_GetUtcDateTimeByTimezone(DATEADD(dd,DATEDIFF(dd,'1900',[date]),StartTime),@timezone)  StartTime ,
       dbo.udf_GetUtcDateTimeByTimezone(DATEADD(dd,DATEDIFF(dd,'1900',[date]),EndTime),@timezone)  EndTime ,
       ReasonId ,
       LocationId ,
       isAvailable ,
	   dbo.udf_GetUtcDateTimeByTimezone([date],@timezone) Date ,
	    dbo.udf_GetUtcDateTimeByTimezone([endDate],@timezone) endDate ,
	   Duration 	
FROM OPENJSON(@AvailabilityJson) 
WITH ( OrgMemberAvailabilityId int,
       DayId int,
       StartTime datetime2,
       EndTime datetime2,
       ReasonId int,
       LocationId int,
       isAvailable bit,
	   Date datetime2,
	   EndDate datetime2,
	   Duration varchar(10),
	   isAvailable bit
	   ) as Avail 
union
SELECT 
OrgMemberAvailabilityId ,
       DayId ,
    dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',[date]),StartTime),@timezone)  StartTime ,
    dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',[EndDate]),EndTime),@timezone)  EndTime ,
       ReasonId ,
       LocationId ,
       isAvailable ,
	   dbo.udf_GetUtcDateTimeByTimezone([date],@timezone) Date,
	   	    dbo.udf_GetUtcDateTimeByTimezone([endDate],@timezone) endDate ,
	   Duration 	 
FROM OPENJSON(@NonAvailabilityJson) 
WITH ( OrgMemberAvailabilityId int,
       DayId int,
       StartTime DATETIME2,
       EndTime DATETIME2,
       ReasonId int,
       LocationId int,
       isAvailable bit,
	   Date DATETIME2,
	   EndDate datetime2,
	   Duration varchar(10),
	   isAvailable bit
	   ) as nonAvail) t ;

--select * from #tempAvailabilty 
--drop table #tempAvailabilty 
--rollback tran
--return
--select * from org.AuditLogs
--select null as a,DayId b,'Create' as c,201 as d,null as e,@userid  as f,1  as g,@currentdate as h,'ManageAvalability' as i,null as j,null as k,null as l,@IpAddress as m,1 as n,'Success' as o,null as p 
declare @tableId int
select @tableId=AuditLogTableId from org.AuditLogTable where tablename='OrgMemberAvailability';
select  AuditLogColumnId,ColumnName into #AuditLogColumn from [org].[AuditLogColumn]  where AuditLogTableId=@tableId;

set @oldvalues=
		(
		select * from [org].OrgMemberAvailability WHERE OrgMemberUserId=@MemberUserId    FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

delete ma
from [org].OrgMemberAvailability ma left join #tempAvailabilty t
on ma.OrgMemberAvailabilityId=t.OrgMemberAvailabilityId
and ma.OrgMemberUserId=@MemberUserId and ma.DayId=t.dayid and t.isAvailable=ma.isAvailable
and  ma.LocationId=t.LocationId
where t.OrgMemberAvailabilityId is null and ma.OrgMemberUserId=@MemberUserId
and ma.LocationId=@LocationId ;

set @newvalues=
		(
		select * from [org].OrgMemberAvailability WHERE OrgMemberUserId=@MemberUserId     FOR JSON PATH, INCLUDE_NULL_VALUES  
		)
  Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
 
		Begin Catch
		End Catch;



insert into [org].OrgMemberAvailability
(OrgMemberUserId,DayId,Date,StartTime,EndTime,isAvailable,CreatedBy,
CreatedOn,CreatedIpAddress,IsActive,LocationId,ReasonId,Duration)
select @MemberUserId,t.DayId,t.Date,t.StartTime,t.EndTime,t.isAvailable,@UserId CreatedBy,
@currentdate CreatedOn,@IpAddress CreatedIpAddress,1 IsActive,@LocationId,t.ReasonId,isnull(t.Duration ,'')
from  #tempAvailabilty t left join [org].OrgMemberAvailability ma
on t.OrgMemberUserId=ma.OrgMemberUserId
and t.DayId=ma.DayId and t.isAvailable=ma.isAvailable
and t.OrgMemberAvailabilityId=ma.OrgMemberAvailabilityId
and t.LocationId=ma.LocationId
where isnull(t.OrgMemberAvailabilityId,0)=0 and ma.OrgMemberAvailabilityId is null;
  set @oldvalues='[]'
		set @newvalues=
		(
		select * from [org].OrgMemberAvailability WHERE OrgMemberUserId=@MemberUserId
		and OrgMemberAvailabilityId not in (select OrgMemberAvailabilityId from   #tempAvailabilty where
		isnull(OrgMemberAvailabilityId,0)<>0)
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
 
		Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
		Begin Catch		
		End Catch;		


set @oldvalues=
		(
		select * from [org].OrgMemberAvailability WHERE OrgMemberUserId=@MemberUserId
		and OrgMemberAvailabilityId  in (select OrgMemberAvailabilityId from   #tempAvailabilty where
		isnull(OrgMemberAvailabilityId,0)<>0)
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

update ma
set 
StartTime=t.StartTime,
EndTime=t.EndTime,
Duration=t.Duration,
Date=case when isnull(t.dayid,0)=0 then  t.Date  else ma.Date end,
LastModifiedBy=@UserId,
LastModifiedOn=@currentdate,
LastModifiedIpAddress=@IpAddress,
ReasonId=t.ReasonId
from [org].OrgMemberAvailability ma  inner join  
#tempAvailabilty t
on ma.OrgMemberAvailabilityId=t.OrgMemberAvailabilityId 
and ma.OrgMemberUserId=@MemberUserId and ma.LocationId=@LocationId 
and t.OrgMemberAvailabilityId<>0;


set @newvalues=
		(
		select * from [org].OrgMemberAvailability WHERE OrgMemberUserId=@MemberUserId
		and OrgMemberAvailabilityId  in (select OrgMemberAvailabilityId from   #tempAvailabilty where
		isnull(OrgMemberAvailabilityId,0)<>0)
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

  Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
			Begin Catch		
		End Catch;
drop table #tempAvailabilty;

SELECT 200 AS Status , 'Member Availability saved successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;
 COMMIT TRANSACTION
END
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION
      drop table if exists #tempAvailabilty;
		--set @success=0
	  SELECT 500 AS STATUS
			, 'Something went wrong. Request cannot be processed.' AS [Message]
			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess
	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
	 source,created_datetime,created_by)
	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
	 ERROR_PROCEDURE(),@CurrentDate,@UserId;
END CATCH	
end