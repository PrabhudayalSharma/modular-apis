/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to save appointment and recurrence appointment
Description   : 
*/
CREATE   procedure [dbo].[usp_admSaveClientAppointment]
@AppointmentId int=0,
@ClientId int=0,
@StartDate datetime2=null,
@StartTime varchar(50)=null,
@EndTime varchar(50)=null,
@LocationID int=0,
@AppointmentTypeId int=null,
@OrgMemberId int=0,
@Notes varchar(200)='',
@IsActive bit=1,
@IsDeleted bit=0,
@ColorID int=null,
@StatusId int=null,
@Fees decimal=null,
@isNonPatient bit=null,
@ChooseRoom nvarchar(max)=null,
@ModifierId nvarchar(max)=null,
@OrganizationId int=null,
--@RecurringAppointmentId int=null,
@isRecurring bit=null,
@ServiceUnit varchar(200)=null,
--@isSentReminderMail bit=null,
--@isSentSMS bit=null,
--@isPrimeToBill bit=null,
@isPaynow bit=null,
--@ClaimsCPTId int=null,
--@isCheckIn bit=null,
--@CheckInTime datetime2=null,
--@CheckOutTime datetime2=null,
--@isResendLink bit=null,
@UserId int,
@IpAddress NVARCHAR(200)='',
@RecurrenceJson varchar(max)='',
@addOnAppointmentTypeJson varchar(max)='',
@groupId int=0,
@action varchar(1)=''
as
begin


--SET XACT_ABORT ON;
Set Nocount On;
Declare @currentdate datetime2=getutcdate(),@min int,@max int,
@timezone varchar(10)='pst',
@startdatetime datetime2 ,@enddatetime datetime2,@AuditLogTableId int;
Declare
@RecurringAppointmentId int=null,
@type int,
@ProgressNote varchar(500),    
@daysOfWeek varchar(max), 
@endDate  datetime2,
@repeatPattern int,
@maxNumOfAppointments int,
@endRecuAppointments varchar(100),
@recurringMessage varchar(1000),
@tablename varchar(200)='[pat].[ClientAppointments]',
@Screen varchar(200)='Appointment',
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='',
@uniquekey NVARCHAR(200)='AppointmentId';

declare @appointmentTypetemp table(
AppointmentTypeInfoId int,
appointmentTypeId int,
fees decimal,
ModifierId VARCHAR(200)
)

Declare @GroupClients table
(
Id int identity(1,1),
ClientId int
)

if(isnull(@groupId,0)<>0)
Begin

insert into @GroupClients(ClientId)
select ClientId from org.OrgPatientGroupEnrollment where isactive=1 and isdeleted=0
and GroupAssignmentId=@groupId;

End

if @action<>'d'
Begin

	if(isnull(@RecurrenceJson,'')<>'')
	Begin
		SELECT  
		@RecurringAppointmentId=RecurringAppointmentId,
		@type=type,
		@daysOfWeek =daysOfWeek, 
		@endDate  =endDate,
		@repeatPattern =repeatPattern,
		@maxNumOfAppointments =maxNumOfAppointments,
		@endRecuAppointments =endRecuAppointments,
		@recurringMessage =recurringMessage
		FROM OPENJSON(@RecurrenceJson) 
		WITH (     
			   daysOfWeek nvarchar(max) '$."DaysOfWeek"' AS JSON,
			   type int '$."Type"',
			   endDate  datetime2 '$."EndDate"',
			   repeatPattern int '$."RepeatPattern"',
			  maxNumOfAppointments int '$."MaxNumOfAppointments"',
			  endRecuAppointments nvarchar(100) '$."EndRecuAppointments"',
			  recurringMessage nvarchar(1000) '$.RecurringMessage',
			  recurringAppointmentId int '$."RecurringAppointmentId"
			  '
			   ) as Avail;
	End
	if(isnull(@addOnAppointmentTypeJson,'')<>'')
	Begin
		   insert into @appointmentTypetemp
		SELECT *
		FROM OPENJSON(@addOnAppointmentTypeJson) WITH (
			AppointmentTypeInfoId VARCHAR(200) '$.AppointmentTypeInfoId',
			appointmentTypeId VARCHAR(200) '$.appointmentTypeId',
			Fees decimal '$.Fees',
			ModifierId VARCHAR(200) '$.ModifierId'
		);
	End
end


BEGIN TRY
BEGIN TRANSACTION;
BEGIN

select @AuditLogTableId =AuditLogTableId from [org].[AuditLogTable] where 
TableName='[pat].[ClientAppointments]';

select @timezone=TimeZone from org.OrgFacilitySetupLocations 
where OrgFacilitySetupLocationsId=@LocationId and OrganizationId=@OrganizationId;

set @timezone=isnull(@timezone,'pst');


set @startdatetime= dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),@StartTime),@timezone) ;
set @enddatetime= dbo.udf_GetUtcDateTimeByTimezone( DATEADD(dd,DATEDIFF(dd,'1900',@StartDate),@EndTime),@timezone); 
set @StartDate= dbo.udf_GetUtcDateTimeByTimezone(@StartDate,@timezone);



SELECT @StartTime=FORMAT(@startdatetime,'hh:mm tt')
SELECT @EndTime=FORMAT(@enddatetime,'hh:mm tt')

--tranasction logic
 if (@action ='d')
 begin

		select @groupId=groupId,@StartDate=StartDate,@Starttime =StartTime,@OrgMemberId=OrgMemberId from [pat].[ClientAppointments] WHERE AppointmentId=@AppointmentId  ;
		set @groupId=isnull(@groupId,0)

		--where 


       if (@isRecurring=0)
	   begin	   		
		
		select a.ClientId,a.StartDate,a.StartTime,a.AppointmentId,a.OrgMemberId into #tempAppointment from 	
		[pat].[ClientAppointments] a  where a.groupId=@groupId and StartTime=@Starttime and StartDate=@StartDate and @OrgMemberId=@OrgMemberId
		union
		select a.ClientId,a.StartDate,a.StartTime,a.AppointmentId,a.OrgMemberId from 	
		[pat].[ClientAppointments] a  where AppointmentId=@AppointmentId and StartTime=@Starttime and StartDate=@StartDate and @OrgMemberId=@OrgMemberId
		

	   set @oldvalues=
		(
		select * from [pat].[ClientAppointments] WHERE AppointmentId in(select AppointmentId from #tempAppointment)   FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

		update pat.ClientAppointments
		set	
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress	
		where  AppointmentId in(select AppointmentId from #tempAppointment)  ;


		 set @newvalues=
		(
		select * from [pat].[ClientAppointments] WHERE AppointmentId in(select AppointmentId from #tempAppointment)    FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

	   Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try

		Begin Catch
		
		End Catch;

		update org.AppointmentTypeInfo
		set 
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress	
		where AppointmentId in(select AppointmentId from #tempAppointment)  ;


		update prog.ProgressNotes
        set 
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress	
		where AppointmentId in(select AppointmentId from #tempAppointment)  and status='Pending';

       end
	   else
	   begin

	   select @RecurringAppointmentId=RecurringAppointmentId,@StartDate=StartDate
	   from pat.ClientAppointments  where AppointmentId=@AppointmentId
	
	   DECLARE @AptIds VARCHAR(max);

	   select @AptIds = COALESCE(@AptIds + ',', '') + CAST(AppointmentId AS VARCHAR) 
	   from  pat.ClientAppointments where RecurringAppointmentId=@RecurringAppointmentId
	   and isnull(isPrimeToBill,0)=0 and StartDate>=@StartDate;

	  

	  	set @oldvalues=
		(
		select * from [pat].[ClientAppointments] where AppointmentId in (
				select item from dbo.SplitString(@AptIds,',') where item<>''
			)    FOR JSON PATH, INCLUDE_NULL_VALUES  
		)
       update pat.ClientAppointments
		set	
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress	
		where AppointmentId in (
		select item from dbo.SplitString(@AptIds,',') where item<>''
		)
		;


		set @newvalues=
		(
		select * from [pat].[ClientAppointments] where AppointmentId in (
				select item from dbo.SplitString(@AptIds,',') where item<>''
			)    FOR JSON PATH, INCLUDE_NULL_VALUES   
		)

	   Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try

		Begin Catch
		
		End Catch;

		update org.AppointmentTypeInfo
		set 
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress	
		where AppointmentId in (
		select item from dbo.SplitString(@AptIds,',') where item<>''
		)
		;

		insert into prog.ProgressNotesLog(
					ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId)
					select ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId from  prog.ProgressNotes
		     where AppointmentId in (
		     select item from dbo.SplitString(@AptIds,',') where item<>''
		    )		    
	        and isdeleted=0  and status='Pending';


		update prog.ProgressNotes
        set 
		IsActive =0,
		IsDeleted =1,
		DeletedBy =@Userid,
		DeletedOn =@currentdate,
		DeletedIpAddress =@ipaddress,
		VersionId=VersionId+1
		where AppointmentId in (
		select item from dbo.SplitString(@AptIds,',') where item<>''
		)
		 and status='Pending';	

	   end
		SELECT 200 AS Status , 'Appointment removed successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;
 end
 else
 begin
 --add/update appointment  

       if @isRecurring=1 --recurring started
	   begin


	   	Declare @MinStartDate datetime2 ,@MaxEndDate datetime2,@tableCount int
		Declare @repeatSequence int=@repeatPattern
		Declare @sequnecelimit int=365

		if(@endRecuAppointments='OnDate')
		begin
		set @enddate= dbo.udf_GetUtcDateTimeByTimezone(@enddate,@timezone);
		set @sequnecelimit =Datediff(dd,@StartDate,@enddate)+1;
		end
	
		select 
		SeriesNo, DENSE_RANK() OVER   
			(PARTITION BY DATEPART(dw,DATEADD(DAY,SeriesNo-1,@StartDate)) ORDER BY SeriesNo asc) AS WeekNo,
		DATEADD(DAY,SeriesNo-1,@StartDate) SequenceDate,
		DATEPART(dw,DATEADD(DAY,SeriesNo-1,@StartDate)) DayId,
		DATEADD(DAY,SeriesNo-1,@startdatetime) StartDateTime,
		DATEADD(DAY,SeriesNo-1,@enddatetime) EndDatetime
		,cast (0 as bit) isAvailable,cast (0 as bit) isOverlap
		,cast (0 as int)  RecurringAppointmentId 
		into #tmpSeriesDates
		from dbo.Series s where 
		SeriesNo<@sequnecelimit;


		
		if (@type=1)--week
		begin
		
			delete from #tmpSeriesDates
			where WeekNo not in (select ((WeekNo*@repeatSequence)+1)-@repeatSequence from #tmpSeriesDates);
			--select @daysOfWeek
			delete from #tmpSeriesDates where dayid not in(			
			SELECT value+1 FROM OpenJson(@daysOfWeek))

			declare @tempseriesno int	
			
			select @tempseriesno=SeriesNo from(
			select    ROW_NUMBER() OVER(ORDER BY SeriesNo ASC) AS Row#,	*	 from #tmpSeriesDates) t
              where Row#<=@maxNumOfAppointments

			   delete from #tmpSeriesDates where SeriesNo>@tempseriesno				
		end
		else
		begin
			delete from #tmpSeriesDates
			where SeriesNo not in (select ((SeriesNo*@repeatSequence)+1)-@repeatSequence from #tmpSeriesDates);
		end
	
		update t
		set isAvailable=1
		from  #tmpSeriesDates t inner join 
			[org].OrgMemberAvailability ma 
			on ma.dayid= t.DayId and ma.dayid>0 and ma.OrgMemberUserId=@OrgMemberId and
			ma.isactive=1 and ma.isdeleted=0 and ma.isAvailable=1
			and (ma.LocationId =@LocationId or @LocationId=0)
			and DATEADD(dd,DATEDIFF(dd,StartTime,t.StartDateTime),StartTime)<=t.StartDateTime
			 and (DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
		then dateadd(dd,1,t.StartDateTime) else t.StartDateTime end)),EndTime))>=t.EndDatetime;

		
		update t
		set isAvailable=1
		from  #tmpSeriesDates t inner join 
				[org].OrgMemberAvailability ma 
				on t.SequenceDate=ma.[Date] and ma.dayid=0 and ma.isAvailable=1
				and ma.StartTime<=  t.StartDateTime and ma.EndTime>= t.EndDatetime;
				

		update t set isOverlap=1 ,RecurringAppointmentId=apt.RecurringAppointmentId
		from #tmpSeriesDates t inner join
				pat.ClientAppointments apt on 
				t.SequenceDate=apt.StartDate
				and OrganizationId=@OrganizationId and OrgMemberId=@OrgMemberId and IsActive=1 and IsDeleted=0 
				    and (
				  ( StartTime<=t.startdatetime and  endTime>=t.startdatetime)  
				  or
				  (	StartTime<=t.enddatetime and  endTime>=t.enddatetime  )
				  or 
				  (StartTime>=t.startdatetime and StartTime<=t.enddatetime)
				  or 
				  (endTime>=t.startdatetime and endTime<=t.enddatetime)
				  );
		
	


		select @MinStartDate=min(StartDateTime),
		      @MaxEndDate=max(EndDatetime),@tableCount=COUNT(1)
		from #tmpSeriesDates where isAvailable=1 and isOverlap=0;
	
		 set @tableCount =case when  isnull(@maxNumOfAppointments,0)>0 then  @maxNumOfAppointments
		 else @tableCount end;	 
		
		

		 if @AppointmentId =0
		 begin
		 	if (@tableCount=0)
			Begin
					  select 403 as Status , 'Availability not found.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;
					  RollBack Transaction
					  return
			end;
		

		    insert into [pat].RecurringAppointment
		    (StartDateTime , EndDateTime,OrgMemberId, OrganizationId,
			   IsApproved ,RecurringMessage,RecurringScheduleId ,RepeatEvery ,
			   WeekDayNames ,  Indefinite , EndOnDate , endoccurence , MaxNoOfAppt
			   ,IsActive,IsDeleted,	CreatedBy,CreatedOn,CreatedIpAddress		   )
		   select 	  @MinStartDate StartDateTime ,@MaxEndDate EndDateTime,@OrgMemberId, @OrganizationId,
			   1 ,@recurringMessage,@type ,@repeatPattern ,
			   @daysOfWeek , 
			case when @endRecuAppointments='Never' then 1 else 0 end   Indefinite ,
			@endDate , @maxNumOfAppointments  endoccurence,@maxNumOfAppointments
			,1,0,@UserId,@currentdate,@IpAddress;

			 SELECT @RecurringAppointmentId=scope_identity();

			 if (@groupId=0)
			 Begin

			 insert into pat.ClientAppointments(
				 OrganizationId, ClientId ,  StartDate , StartTime ,
				 EndTime , LocationID ,  AppointmentTypeId , ClaimsCPTId , OrgMemberId ,
				 Notes , ColorID , StatusId, Fees , isNonPatient, ModifierId , ChooseRoom , ServiceUnit ,
				 isPaynow,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,RecurringAppointmentId,
				 isRecurring,GroupId,IsGroupAppointment)
		    select TOP (@tableCount)  @OrganizationId,@ClientId ,  SequenceDate , StartDateTime ,
			 EndDatetime , @LocationID ,  @AppointmentTypeId , null , @OrgMemberId ,
			  @Notes ,  @ColorID , @StatusId, @Fees , @isNonPatient, @ModifierId , @ChooseRoom , @ServiceUnit ,
			  @isPaynow,@UserId,@currentdate,@IpAddress,1,0,@RecurringAppointmentId,1,@GroupId,1
			  from #tmpSeriesDates where isAvailable=1 and isOverlap=0
			  order by SeriesNo
		        ; 
			End
			Else
			Begin
			   select  @min=min(id) ,@max=max(id)   from @GroupClients;

			   while @min<=@max
			   Begin
			   set @ClientId=0;
			   select  @ClientId= ClientId from @GroupClients where id=@min;

			     insert into pat.ClientAppointments(
				 OrganizationId, ClientId ,  StartDate , StartTime ,
				 EndTime , LocationID ,  AppointmentTypeId , ClaimsCPTId , OrgMemberId ,
				 Notes , ColorID , StatusId, Fees , isNonPatient, ModifierId , ChooseRoom , ServiceUnit ,
				 isPaynow,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,RecurringAppointmentId,
				 isRecurring,GroupId,IsGroupAppointment)
				select TOP (@tableCount)  @OrganizationId,@ClientId ,  SequenceDate , StartDateTime ,
				 EndDatetime , @LocationID ,  @AppointmentTypeId , null , @OrgMemberId ,
				  @Notes ,  @ColorID , @StatusId, @Fees , @isNonPatient, @ModifierId , @ChooseRoom , @ServiceUnit ,
				  @isPaynow,@UserId,@currentdate,@IpAddress,1,0,@RecurringAppointmentId,1,@groupId,1
				  from #tmpSeriesDates where isAvailable=1 and isOverlap=0
				  order by SeriesNo
					; 


			   set @min=@min+1
			   End
			
		
			

			End

	    set @oldvalues='[]';
		set @newvalues=
		(
		select * from [pat].[ClientAppointments] WHERE RecurringAppointmentId=@RecurringAppointmentId    
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);

		Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try

		Begin Catch
		
		End Catch;

	
			  
		   insert into org.AppointmentTypeInfo
		     (AppointmentTypeId,AppointmentId,Fees,ModifierId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)
		    select @AppointmentTypeId,AppointmentId,@Fees,@ModifierId,@UserId,@currentdate,@IpAddress,1,0
		    from pat.ClientAppointments where RecurringAppointmentId=@RecurringAppointmentId
			union			
		    select t.AppointmentTypeId,a.AppointmentId,t.Fees,t.ModifierId,@userid,@currentdate,@IpAddress,
			a.IsActive,a.IsDeleted		
		    from pat.ClientAppointments a
		     cross join @appointmentTypetemp  t
		     where RecurringAppointmentId=@RecurringAppointmentId;
				

		   insert into prog.ProgressNotes(
					 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , IsActive  ,
					 IsDeleted  , AppointmentDate  , CreatedOn , OrganizationId , CreatedBy , CreatedIpAddress,
					 Versionid,RecurringAppointmentId
					)
					select 
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end	,
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end,	
					ProgressNoteTypeId,
					@ClientId,@OrgMemberId,CPTCode,'Pending',apt.AppointmentId,
					1,0,@StartDate,@currentdate,@OrganizationId,@UserId,@IpAddress,1,@RecurringAppointmentId
					from org.[Procedure] p 
					inner join 
					pat.ClientAppointments  apt on apt.AppointmentTypeId=p.ProcedureAppointmentId
					and RecurringAppointmentId=@RecurringAppointmentId
					and  ProcedureAppointmentId=@AppointmentTypeId;

			  SELECT 200 AS Status , 'Appointment added successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;

		 end
		 else--update
		 Begin	 

		

		 
		 delete from #tmpSeriesDates where RecurringAppointmentId<>@RecurringAppointmentId and  RecurringAppointmentId >0;

		
		 --select @MinStartDate=min(StartDateTime),
		 --     @MaxEndDate=max(EndDatetime),@tableCount=COUNT(1)
		 --from #tmpSeriesDates where isAvailable=1 and isOverlap=1 and RecurringAppointmentId=@RecurringAppointmentId;
		 --select @MinStartDate,@MaxEndDate
		 --select * from #tmpSeriesDates

		 select @MinStartDate=StartDateTime
		 from [pat].RecurringAppointment  where RecurringAppointmentId=@RecurringAppointmentId

		 select @MaxEndDate=max(EndDatetime)
		 from #tmpSeriesDates where isAvailable=1 ;

		 update [pat].RecurringAppointment
		 set 
		 StartDateTime =@MinStartDate , 
		 EndDateTime= @MaxEndDate ,
		 OrgMemberId=@OrgMemberId, 
		 OrganizationId=@OrganizationId,
		 IsApproved =1,
		 RecurringMessage=@recurringMessage,
		 RecurringScheduleId=@type ,
		 RepeatEvery=@repeatPattern ,
		 WeekDayNames =@daysOfWeek,
		 Indefinite=case when @endRecuAppointments='Never' then 1 else 0 end , 
		 EndOnDate=@endDate , 
		 endoccurence=@maxNumOfAppointments , 
		 MaxNoOfAppt=@maxNumOfAppointments,
		 IsActive=@IsActive,
		 IsDeleted=IsDeleted,	
		 LastModifiedBy=@UserId,
		 LastModifiedOn=@currentdate,
	     LastModifiedIpAddress=@IpAddress
		 where RecurringAppointmentId=@RecurringAppointmentId and 
		  StartDateTime>=@currentdate ;



		set @oldvalues=
		(
		select * from [pat].[ClientAppointments] WHERE RecurringAppointmentId=@RecurringAppointmentId  
		and  StartDate>=@currentdate
		FOR JSON PATH, INCLUDE_NULL_VALUES   
		);


		 update pat.ClientAppointments
			set
				--ClientId =@ClientId,
				StartDate =t.SequenceDate ,
				StartTime =t.StartDateTime,
				LocationID =@LocationID,
				AppointmentTypeId =@AppointmentTypeId,
				OrgMemberId =@OrgMemberId,
				Notes =@Notes,
				LastModifiedBy =@Userid,
				LastModifiedOn =@currentdate,
				LastModifiedIpAddress =@ipaddress,
				IsActive =@IsActive,
				IsDeleted =@IsDeleted,
				--DeletedBy =@DeletedBy,
				--DeletedOn =@DeletedOn,
				--DeletedIpAddress =@DeletedIpAddress,
				ColorID =@ColorID,
				StatusId =@StatusId,
				EndTime =t.endDateTime,
				Fees =@Fees,
				isNonPatient =@isNonPatient,
				ChooseRoom =@ChooseRoom,
				ModifierId =@ModifierId,
				OrganizationId =@OrganizationId,
				--RecurringAppointmentId =@RecurringAppointmentId,
				--isRecurring =@isRecurring,
				ServiceUnit =@ServiceUnit,
				--isSentReminderMail =isnull(@isSentReminderMail,0),
				--isSentSMS =isnull(@isSentSMS,0),
				--isPrimeToBill =isnull(@isPrimeToBill,0),
				isPaynow =@isPaynow
				--ClaimsCPTId =@ClaimsCPTId
				--isCheckIn =@isCheckIn,
				--CheckInTime =@CheckInTime,
				--CheckOutTime =@CheckOutTime,
				--isResendLink =@isResendLink
			from 	pat.ClientAppointments p 
		 inner join #tmpSeriesDates t on p.RecurringAppointmentId=t.RecurringAppointmentId
		 and p.StartDate =t.SequenceDate and  p.StartDate>=@currentdate ;

		
		 update pat.ClientAppointments
		   set  IsActive =0,
				IsDeleted =1,
				LastModifiedBy =@Userid,
				LastModifiedOn =@currentdate,
				LastModifiedIpAddress =@ipaddress			
		 	from pat.ClientAppointments p 
		 left join #tmpSeriesDates t on p.RecurringAppointmentId=t.RecurringAppointmentId
		 and p.StartDate =t.SequenceDate and  p.StartDate>=@currentdate
		 where t.SequenceDate is null  and  p.StartDate>=@currentdate  
		 and p.RecurringAppointmentId=@RecurringAppointmentId
		 ;
		 	
		update pat.ClientAppointments
		set  IsActive =1,
				IsDeleted =0,
				LastModifiedBy =@Userid,
				LastModifiedOn =@currentdate,
				LastModifiedIpAddress =@ipaddress		
		from pat.ClientAppointments p 
		 inner join #tmpSeriesDates t 
		 on p.StartDate =t.SequenceDate-- and  p.StartDate>=@currentdate
	      and p.RecurringAppointmentId=@RecurringAppointmentId and IsDeleted=1
		 ;



	   	 if (@groupId=0)
			 Begin

			 insert into pat.ClientAppointments(
					 OrganizationId, ClientId ,  StartDate , StartTime ,
					 EndTime , LocationID ,  AppointmentTypeId , ClaimsCPTId , OrgMemberId ,
					 Notes , ColorID , StatusId, Fees , isNonPatient, ModifierId , ChooseRoom , ServiceUnit ,
					 isPaynow,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,RecurringAppointmentId)
			 select   @OrganizationId,@ClientId ,  SequenceDate , StartDateTime ,
				 EndDatetime , @LocationID ,  @AppointmentTypeId , null , @OrgMemberId ,
				  @Notes ,  @ColorID , @StatusId, @Fees , @isNonPatient, @ModifierId , @ChooseRoom , @ServiceUnit ,
				  @isPaynow,@UserId,@currentdate,@IpAddress,1,0,@RecurringAppointmentId
				  from #tmpSeriesDates where isAvailable=1 and isOverlap=0 and isnull(RecurringAppointmentId,0)=0
			order by SeriesNo;
		        ; 
			End
			Else
			Begin
			   select  @min=min(id) ,@max=max(id)   from @GroupClients;
			 
			  Update pat.ClientAppointments
			   Set 
			   isActive=0,
			   isDeleted=1
			   where GroupId=@groupId and ClientId not  in(
			   select ClientId from @GroupClients
		      ) and starttime>=@currentdate and isnull(@groupId,0)<>0;

			   while @min<=@max
			   Begin
			    set @ClientId=0;
			    select  @ClientId= ClientId from @GroupClients where id=@min;
			
			     insert into pat.ClientAppointments(
				 OrganizationId, ClientId ,  StartDate , StartTime ,
				 EndTime , LocationID ,  AppointmentTypeId , ClaimsCPTId , OrgMemberId ,
				 Notes , ColorID , StatusId, Fees , isNonPatient, ModifierId , ChooseRoom , ServiceUnit ,
				 isPaynow,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,RecurringAppointmentId,
				 isRecurring,GroupId,IsGroupAppointment)
					 select   @OrganizationId,@ClientId ,  SequenceDate , StartDateTime ,
				 EndDatetime , @LocationID ,  @AppointmentTypeId , null , @OrgMemberId ,
				  @Notes ,  @ColorID , @StatusId, @Fees , @isNonPatient, @ModifierId , @ChooseRoom , @ServiceUnit ,
				  @isPaynow,@UserId,@currentdate,@IpAddress,1,0,@RecurringAppointmentId,1,@groupId,1
				  from #tmpSeriesDates where isAvailable=1 and isOverlap=0 and isnull(RecurringAppointmentId,0)=0
			order by SeriesNo;


			   set @min=@min+1
			   End	
			End	

		set @newvalues=
		(
		select * from [pat].[ClientAppointments] WHERE RecurringAppointmentId=@RecurringAppointmentId  
		and  StartDate>=@currentdate
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);

		Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try

		Begin Catch
		
		End Catch;
		   
         insert into org.AppointmentTypeInfo
		 (AppointmentTypeId,AppointmentId,Fees,ModifierId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)
		 select apt.AppointmentTypeId,apt.AppointmentId,@Fees,@ModifierId,@UserId,@currentdate,@IpAddress,1,0
		  from  pat.ClientAppointments apt  left join org.AppointmentTypeInfo a
		  on a.AppointmentId=apt.AppointmentId and apt.AppointmentTypeId=a.AppointmentTypeId
		  where  RecurringAppointmentId=@RecurringAppointmentId
		  and a.AppointmentId is  null and  apt.StartDate>=@currentdate;
	


		  update org.AppointmentTypeInfo
		  set 
		    AppointmentTypeId=apt.AppointmentTypeId,
			AppointmentId=apt.AppointmentId,
			Fees=apt.Fees,
			ModifierId=apt.ModifierId,
			LastModifiedBy=@UserId,
			LastModifiedOn=@currentdate,
			LastModifiedIpAddress=@IpAddress,
			IsActive=apt.IsActive,
			IsDeleted=apt.IsDeleted
		  from  pat.ClientAppointments apt  inner join org.AppointmentTypeInfo a
		  on a.AppointmentId=apt.AppointmentId and apt.AppointmentTypeId=a.AppointmentTypeId
		  where  RecurringAppointmentId=@RecurringAppointmentId and  apt.StartDate>=@currentdate ;




 

		  select t.AppointmentTypeId,a.AppointmentId,t.Fees,t.ModifierId,a.IsActive,a.IsDeleted,a.StartDate
		  into #appointmentTypetemp
		  from pat.ClientAppointments a
		   cross join @appointmentTypetemp  t
		   where RecurringAppointmentId=@RecurringAppointmentId and t.appointmentTypeId<>a.appointmentTypeId;



		      update org.AppointmentTypeInfo
		  set 
		    AppointmentTypeId=apt.AppointmentTypeId,
			AppointmentId=apt.AppointmentId,
			Fees=apt.Fees,
			ModifierId=apt.ModifierId,
			LastModifiedBy=@UserId,
			LastModifiedOn=@currentdate,
			LastModifiedIpAddress=@IpAddress,
			IsActive=apt.IsActive,
			IsDeleted=apt.IsDeleted
		  from  #appointmentTypetemp apt  inner join org.AppointmentTypeInfo a
		  on a.AppointmentId=apt.AppointmentId and apt.appointmentTypeId=a.AppointmentTypeId
		  where    apt.StartDate>=@currentdate ;

	
		 insert into org.AppointmentTypeInfo
		 (AppointmentTypeId,AppointmentId,Fees,ModifierId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)
		 select apt.AppointmentTypeId,apt.AppointmentId,apt.Fees,apt.ModifierId,@UserId,@currentdate,@IpAddress,1,0
		  from  #appointmentTypetemp apt  left join org.AppointmentTypeInfo a
		  on a.AppointmentId=apt.AppointmentId and apt.appointmentTypeId=a.AppointmentTypeId
		 where  a.AppointmentId is  null and a.AppointmentTypeId is null and apt.isdeleted=1;

		  --to add log
		 insert into prog.ProgressNotesLog(
					ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId)
			select ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					p.ClientId,ProviderId,CPTCode,Status,p.CreatedBy,p.CreatedOn,p.CreatedIpAddress,
					p.LastModifiedBy,p.LastModifiedOn,p.LastModifiedIpAddress,p.IsActive,
					p.IsDeleted,p.DeletedBy,p.DeletedOn,p.DeletedIpAddress,p.AppointmentId,p.RecurringAppointmentId,
					p.AppointmentDate,FileUrl,p.OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,p.VersionId
			from  prog.ProgressNotes p inner join pat.ClientAppointments apt
			on p.AppointmentId=apt.AppointmentId and apt.RecurringAppointmentId=@RecurringAppointmentId
			where  p.isdeleted=0  and status='Pending' and  apt.StartDate>=@currentdate;

		  insert into prog.ProgressNotes(
					 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , IsActive  ,
					 IsDeleted  , AppointmentDate  , CreatedOn , OrganizationId , CreatedBy , CreatedIpAddress,
					 Versionid,RecurringAppointmentId
					)
		  select 
					case 
						when p.ProgressNoteTypeId=1 then 'Discharge Note'
						when p.ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when p.ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when p.ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when p.ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when p.ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when p.ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when p.ProgressNoteTypeId=8 then 'Treatment Note'
						when p.ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end	,
					case 
						when p.ProgressNoteTypeId=1 then 'Discharge Note'
						when p.ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when p.ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when p.ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when p.ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when p.ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when p.ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when p.ProgressNoteTypeId=8 then 'Treatment Note'
						when p.ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end,	
					p.ProgressNoteTypeId,
					@ClientId,@OrgMemberId,p.CPTCode,'Pending',apt.AppointmentId,
					1,0,@StartDate,@currentdate,@OrganizationId,@UserId,@IpAddress,1,@RecurringAppointmentId
			from org.[Procedure] p 
					inner join 
					pat.ClientAppointments  apt on apt.AppointmentTypeId=p.ProcedureAppointmentId
					and RecurringAppointmentId=@RecurringAppointmentId
					and  ProcedureAppointmentId=@AppointmentTypeId
					left join prog.ProgressNotes pt on apt.AppointmentId=pt.AppointmentId
					where pt.AppointmentId is null and  apt.StartDate>=@currentdate and apt.OrganizationId=@OrganizationId;



			update pt
			Set
				ProgressNotesTitle=case 
						when p.ProgressNoteTypeId=1 then 'Discharge Note'
						when p.ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when p.ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when p.ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when p.ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when p.ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when p.ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when p.ProgressNoteTypeId=8 then 'Treatment Note'
						when p.ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end	,
				ProgressNotesDescription=	case 
						when p.ProgressNoteTypeId=1 then 'Discharge Note'
						when p.ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when p.ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when p.ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when p.ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when p.ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when p.ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when p.ProgressNoteTypeId=8 then 'Treatment Note'
						when p.ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end,	
				ProgressNoteTypeId=	p.ProgressNoteTypeId,
				ClientId=	@ClientId,
				ProviderId=@OrgMemberId,
				CPTCode=p.CPTCode,
				AppointmentId=pt.AppointmentId,
				IsActive=	1,
				IsDeleted=0,
				AppointmentDate=apt.StartDate,
				LastModifiedBy=@UserId,
				LastModifiedOn=@currentdate,LastModifiedIpAddress=@IpAddress,
				Versionid=Versionid+1,
				RecurringAppointmentId=@RecurringAppointmentId
            from org.[Procedure] p 
					inner join 
					pat.ClientAppointments  apt on apt.AppointmentTypeId=p.ProcedureAppointmentId
					and RecurringAppointmentId=@RecurringAppointmentId
					and  ProcedureAppointmentId=@AppointmentTypeId
					inner join prog.ProgressNotes pt on apt.AppointmentId=pt.AppointmentId
					and pt.OrganizationId=@OrganizationId and apt.StartDate>=@currentdate;

 
		  SELECT 200 AS Status , 'Appointment updated successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;


		 End			

	   end
	   else--non recurrence
	   begin


	   select 
		ma.OrgMemberAvailabilityId,
		ma.OrgMemberUserId ,
		DayId,
			dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,StartTime,@startdatetime),StartTime) , @timezone  )StartTime,
			dbo.udf_DateTimeWithTimezone(DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
			then dateadd(dd,1,@startdatetime) else @startdatetime end)),EndTime) ,@timezone) EndTime ,
		ReasonId ,
		   LocationId ,
		   dbo.udf_DateTimeWithTimezone(Date , @timezone )   Date,
		Duration ,
		 isAvailable,
		 @OrganizationId OrganizationId into #availability from [org].OrgMemberAvailability ma 
		 where  ma.OrgMemberUserId=@OrgMemberId and
		  ma.isactive=1 and ma.isdeleted=0 and ma.isAvailable=1
		 and (ma.LocationId =@LocationId or @LocationId=0)
		 and ( ma.dayid>0 and ma.dayid= DATEPART(dw,@startdatetime  )
		and DATEADD(dd,DATEDIFF(dd,StartTime,@startdatetime),StartTime)<=@startdatetime
		 and (DATEADD(dd,DATEDIFF(dd,EndTime,(Case when DATEDIFF(dd,StartTime,EndTime) >0 
			then dateadd(dd,1,@startdatetime) else @startdatetime end)),EndTime))>=@enddatetime
		 )
		 union
		 select ma.OrgMemberAvailabilityId,
		ma.OrgMemberUserId ,
		DayId,
			dbo.udf_DateTimeWithTimezone(ma.StartTime , @timezone  )StartTime,
			dbo.udf_DateTimeWithTimezone(ma.EndTime ,@timezone) EndTime ,
		ReasonId ,
		   LocationId ,
		   dbo.udf_DateTimeWithTimezone(Date , @timezone )   Date,
		Duration ,
		 isAvailable,
		 @OrganizationId OrganizationId from [org].OrgMemberAvailability ma 
		 where  ma.OrgMemberUserId=@OrgMemberId and
		  ma.isactive=1 and ma.isdeleted=0 and ma.isAvailable=1
		 and (ma.LocationId =@LocationId or @LocationId=0)
		 and ( ma.dayid=0 
		 and StartTime<=@startdatetime
		 and EndTime>=@enddatetime
		 )
		 order by dayid,isAvailable ;

		 if not exists (select * from #availability
		 where dayid not in(
		 select top 1 DATEPART(dw,DATEADD(DAY,1,@startdatetime)  )  from  [org].OrgMemberAvailability ma where (ma.LocationId =@LocationId or @LocationId=0)
		 and isAvailable=0 and ma.OrgMemberUserId=@OrgMemberId and
		  ma.isactive=1 and ma.isdeleted=0 and ( ma.dayid=0 
		  and cast(StartTime as datetime)<=@startdatetime
		 and EndTime>=@enddatetime
		 )))
		 begin
			  select 403 as Status , 'Availability not found for the provider.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;
			  RollBack Transaction
			  return
		 end

 

		 if @AppointmentId =0
		 begin

				if exists(    select   StartTime ,
				    EndTime 
				  from pat.ClientAppointments   
				  where  OrganizationId=@OrganizationId and OrgMemberId=@OrgMemberId and IsActive=1 and IsDeleted=0 
				  and (
				  ( StartTime<=@startdatetime and  endTime>=@startdatetime)  
				  or
				  (	StartTime<=@enddatetime and  endTime>=@enddatetime  )
				  or 
				  (StartTime>=@startdatetime and StartTime<=@enddatetime)
				  or 
				  (endTime>=@startdatetime and endTime<=@enddatetime)
				  )
				)
				begin

					  select 403 as Status , 'Appointment overlapped with other provider appointment.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;
					  RollBack Transaction;
					  return
				end
           --create client appointment
		     --add clientid in GroupClients to add reusability 
		     if (isnull(@groupId,0)=0)
			 Begin
			    insert into @GroupClients(ClientId)
				select @ClientId
			 End
			
		
		     select  @min=min(id) ,@max=max(id)   from @GroupClients;

			 while @min<=@max
			 Begin
			 	set @ClientId=0
			   select  @ClientId=ClientId   from @GroupClients where id=@min;

			   	  insert into pat.ClientAppointments(
				 OrganizationId, ClientId ,  StartDate , StartTime ,
				 EndTime , LocationID ,  AppointmentTypeId , ClaimsCPTId , OrgMemberId ,
				 Notes , ColorID , StatusId, Fees , isNonPatient, ModifierId , ChooseRoom , ServiceUnit ,
				 isPaynow,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,GroupId,IsGroupAppointment)
		      select    @OrganizationId,@ClientId ,  @StartDate , @startdatetime ,
			 @enddatetime , @LocationID ,  @AppointmentTypeId ,null , @OrgMemberId ,
			  @Notes ,  @ColorID , @StatusId, @Fees , @isNonPatient, @ModifierId , @ChooseRoom , @ServiceUnit ,
			  @isPaynow,@UserId,@currentdate,@IpAddress,1,0,
			  case when isnull(@groupId,0) >0 then @groupId else null end,
			   case when isnull(@groupId,0) >0 then 1 else null end
			  ;

			select @AppointmentId=AppointmentId from pat.ClientAppointments
			where OrganizationId=@OrganizationId and ClientId=@ClientId
			and OrgMemberId=@OrgMemberId  and CreatedBy=@UserId and StartDate=@StartDate
			and StartTime=@startdatetime and IsActive=1 and IsDeleted=0
			and CreatedOn=@CurrentDate;
        set @oldvalues='[]'
		set @newvalues=
		(
		select * from [pat].[ClientAppointments] WHERE AppointmentId=@AppointmentId    
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);

		Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
		Begin Catch		
		End Catch;
	
          insert into org.AppointmentTypeInfo
		  (AppointmentTypeId,AppointmentId,Fees,ModifierId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)
		  select @AppointmentTypeId,@AppointmentId,@Fees,@ModifierId,@UserId,@currentdate,@IpAddress,1,0
		  union
		  select  AppointmentTypeId,@AppointmentId,Fees,ModifierId,@userid,@currentdate,@IpAddress,1,0
		  from  @appointmentTypetemp;


		  insert into prog.ProgressNotes(
					 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , IsActive  ,
					 IsDeleted  , AppointmentDate  , CreatedOn , OrganizationId , CreatedBy , CreatedIpAddress,
					 Versionid
					)
					select 
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end	,
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end,	
					ProgressNoteTypeId,
					@ClientId,@OrgMemberId,CPTCode,'Pending',@AppointmentId,
					1,0,@StartDate,@currentdate,@OrganizationId,@UserId,@IpAddress,1
					from org.[Procedure] where ProcedureAppointmentId=@AppointmentTypeId;

			 set @min=@min+1
			 End
		  
	
	

		
			 SELECT 200 AS Status , 'Appointment added successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;

			end
			else
			begin		 	

				if  exists( select   StartTime ,
				    EndTime 
				  from pat.ClientAppointments   
				  where  
				  ((GroupId<>@groupId  and @groupId<>0) or @groupId=0)
				  and  ((@groupId=0 and AppointmentId<>@AppointmentId )  or @groupId<>0)
				  and 
					  OrganizationId=@OrganizationId and OrgMemberId=@OrgMemberId and IsActive=1 and IsDeleted=0
				  and (
				  ( StartTime<=@startdatetime and  endTime>=@startdatetime)  
				  or
				  (	StartTime<=@enddatetime and  endTime>=@enddatetime  )
				  or 
				  (StartTime>=@startdatetime and StartTime<=@enddatetime)
				  or 
				  (endTime>=@startdatetime and endTime<=@enddatetime)
				  )
				)
				begin

					  select 403 as Status , 'Appointment overlapped with other provider appointment.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;
					  RollBack Transaction;
					  return
				end
		
			set @oldvalues=
			(
			select * from [pat].[ClientAppointments] WHERE AppointmentId=@AppointmentId    
			FOR JSON PATH, INCLUDE_NULL_VALUES  
			);
			update pat.ClientAppointments
			set
				ClientId =ClientId,
				StartDate =@StartDate,
				StartTime =@startdatetime,
				LocationID =@LocationID,
				AppointmentTypeId =@AppointmentTypeId,
				OrgMemberId =@OrgMemberId,
				Notes =@Notes,
				LastModifiedBy =@Userid,
				LastModifiedOn =@currentdate,
				LastModifiedIpAddress =@ipaddress,
				IsActive =@IsActive,
				IsDeleted =@IsDeleted,
				--DeletedBy =@DeletedBy,
				--DeletedOn =@DeletedOn,
				--DeletedIpAddress =@DeletedIpAddress,
				ColorID =@ColorID,
				StatusId =@StatusId,
				EndTime =@enddatetime,
				Fees =@Fees,
				isNonPatient =@isNonPatient,
				ChooseRoom =@ChooseRoom,
				ModifierId =@ModifierId,
				OrganizationId =@OrganizationId,
				--RecurringAppointmentId =@RecurringAppointmentId,
				--isRecurring =@isRecurring,
				ServiceUnit =@ServiceUnit,
				--isSentReminderMail =isnull(@isSentReminderMail,0),
				--isSentSMS =isnull(@isSentSMS,0),
				--isPrimeToBill =isnull(@isPrimeToBill,0),
				isPaynow =@isPaynow
				--ClaimsCPTId =@ClaimsCPTId
				--isCheckIn =@isCheckIn,
				--CheckInTime =@CheckInTime,
				--CheckOutTime =@CheckOutTime,
				--isResendLink =@isResendLink
			where   ((GroupId=@groupId  and @groupId<>0) or @groupId=0)
				  and  ((@groupId=0 and AppointmentId=@AppointmentId )  or @groupId<>0)
				  and IsActive=1  and IsDeleted=0 and OrgMemberId=@OrgMemberId and isnull(clientid,0)<>0;
				  ;		


		set @newvalues=
		(
		select * from [pat].[ClientAppointments] WHERE AppointmentId=@AppointmentId    
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);

		Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAppointments]',
			@Screen ='Appointment',
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey ='AppointmentId',
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
		Begin Catch
		
		End Catch;
			update org.AppointmentTypeInfo
			set 
			AppointmentTypeId=@AppointmentTypeId,			
			Fees=@Fees,
			ModifierId=@ModifierId,
			LastModifiedBy =@Userid,
			LastModifiedOn =@currentdate,
			LastModifiedIpAddress =@ipaddress,
			IsActive=@IsActive,
			IsDeleted=@IsDeleted
			where AppointmentId=@AppointmentId;

			update m
			set 
			AppointmentTypeId=t.AppointmentTypeId,			
			Fees=t.Fees,
			ModifierId=t.ModifierId,
			LastModifiedBy =@Userid,
			LastModifiedOn =@currentdate,
			LastModifiedIpAddress =@ipaddress,
			IsActive=@IsActive,
			IsDeleted=@IsDeleted
			from org.AppointmentTypeInfo m inner join @appointmentTypetemp t
			on m.AppointmentTypeId=t.appointmentTypeId and m.AppointmentId=@AppointmentId;


		  insert into org.AppointmentTypeInfo
		  (AppointmentTypeId,AppointmentId,Fees,ModifierId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)
		  select t.AppointmentTypeId,@AppointmentId,t.Fees,t.ModifierId,@Userid,@currentdate,@ipaddress,1,0
			from  @appointmentTypetemp t  left join org.AppointmentTypeInfo m
			on m.AppointmentTypeId=t.appointmentTypeId and m.AppointmentId=@AppointmentId
			where    m.AppointmentId is null


		  --select  AppointmentTypeId,@AppointmentId,Fees,ModifierId,@userid,@currentdate,@IpAddress,1,0
		  --from  @appointmentTypetemp;


	

			/*
			DischargeNote=1,			 LateCancellationNote=2,			 MiscellaneousNote=3,
			 PsychiatricEvaluationNote=4,			 PsychiatricProgessNote=5,			 TherapyIntakeNote=6,
			 TherapyProgressNote=7,			 TreatmentNote=8,			 TelephoneEncounterNote=9
			*/

			if (@AppointmentTypeId <> @AppointmentTypeId)
			begin
			       insert into prog.ProgressNotesLog(
					ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId)
					select ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId
					from  prog.ProgressNotes
					where AppointmentId=@AppointmentId and isdeleted=0  and status='Pending';

			   		update prog.ProgressNotes
					set 
					IsActive =0,
					IsDeleted =1,
					DeletedBy =@Userid,
					DeletedOn =@currentdate,
					DeletedIpAddress =@ipaddress,
					Versionid=Versionid+1
					where AppointmentId=@AppointmentId and status='Pending';

					

					insert into prog.ProgressNotes(
					 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , IsActive  ,
					 IsDeleted  , AppointmentDate  , CreatedOn , OrganizationId , CreatedBy , CreatedIpAddress
					)
					select 
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end	,
					case 
						when ProgressNoteTypeId=1 then 'Discharge Note'
						when ProgressNoteTypeId=2 then 'Late Cancellation Note'
						when ProgressNoteTypeId=3 then 'Miscellaneous Note'
						when ProgressNoteTypeId=4 then 'Psychiatric Evaluation Note'
						when ProgressNoteTypeId=5 then 'Psychiatric Progess Note'
						when ProgressNoteTypeId=6 then 'Therapy Intake Note'
						when ProgressNoteTypeId=7 then 'Therapy Progress Note'
						when ProgressNoteTypeId=8 then 'Treatment Note'
						when ProgressNoteTypeId=9 then 'Telephone Encounter Note'
						else '' end,	
					ProgressNoteTypeId,
					@ClientId,@OrgMemberId,CPTCode,'Pending',@AppointmentId,
					1,0,@StartDate,@currentdate,@OrganizationId,@UserId,@IpAddress
					from org.[Procedure] where ProcedureAppointmentId=@AppointmentTypeId;

			end
			else
			begin
			      insert into prog.ProgressNotesLog(
					ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId)
					select ProgressNotesId,ProgressNotesTitle,ProgressNotesDescription,ProgressNoteTypeId,
					ClientId,ProviderId,CPTCode,Status,CreatedBy,CreatedOn,CreatedIpAddress,
					LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,IsActive,
					IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,AppointmentId,RecurringAppointmentId,
					AppointmentDate,FileUrl,OrganizationId,SignOn,RevisitId,CoProviderId,CoSignOn,
					IsCoSign,RejectionReason,SignByType,VersionId
					from  prog.ProgressNotes
					where AppointmentId=@AppointmentId and isdeleted=0  and status='Pending';

			       update prog.ProgressNotes
					set 
					AppointmentDate=@StartDate,
					ProviderId =@OrgMemberId,				
					LastModifiedBy =@Userid,
			        LastModifiedOn =@currentdate,
			        LastModifiedIpAddress =@ipaddress,
					VersionId=VersionId+1
					where AppointmentId=@AppointmentId and status='Pending';

			end

			SELECT 200 AS Status , 'Appointment updated successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;
        	end
	   end
    
	
	

 end
--select 1/0
COMMIT TRANSACTION
END
END TRY
BEGIN CATCH
	  IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION
      drop table if exists #availability;
		--set @success=0
	  SELECT 500 AS STATUS
			, 'Something went wrong. Request cannot be processed.' AS [Message]
			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess;

	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
	 source,created_datetime,created_by)
	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
	 ERROR_PROCEDURE(),@CurrentDate,@UserId;
END CATCH
 drop table if exists #appointmentTypetemp
 drop table if exists #availability
 drop table if exists  #tempAppointment
end