/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to enable progress Note
Description   : 
*/
Create   procedure dbo.usp_admEnableProgressNote
 @OrganizationId INT,
 @ProgressNoteId int,
 @UserId int=1,
 @IpAddress NVARCHAR(200)='',
 @Screen varchar(50)=''
as
Begin
Set Nocount on
Declare @currentdate datetime2=getutcdate(),@Ids varchar(100),@newid int;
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
where ProgressNotesId =@ProgressNoteId   and OrganizationId=@OrganizationId and IsDeleted=0; 

update prog.ProgressNotes
set IsDeleted=1,
IsActive=0,
VersionId=VersionId+1,
DeletedBy=@UserId,
DeletedOn=@currentdate,
DeletedIpAddress=@IpAddress
where ProgressNotesId =@ProgressNoteId   and OrganizationId=@OrganizationId and IsDeleted=0; 

  insert into prog.ProgressNotes(
					 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , IsActive  ,
					 IsDeleted  , AppointmentDate  , CreatedOn , OrganizationId , CreatedBy , CreatedIpAddress,
					 Versionid,RecurringAppointmentId
					)
select 
 ProgressNotesTitle, ProgressNotesDescription , ProgressNoteTypeId ,
					 ClientId  , ProviderId  , CPTCode  , Status  , AppointmentId  , 1 IsActive  ,
					 0 IsDeleted  , AppointmentDate  ,@currentdate CreatedOn , OrganizationId ,
					 @UserId CreatedBy ,@IpAddress CreatedIpAddress,
					 1 Versionid,RecurringAppointmentId from  prog.ProgressNotes
where ProgressNotesId =@ProgressNoteId   and OrganizationId=@OrganizationId; 
set @newid= scope_identity()
set @Ids=cast(@ProgressNoteId as varchar(15))+','+cast(@newid  as varchar(15))

BEGIN TRY
    Exec dbo.usp_adm_SaveAuditLogFromTableLog 
		@tablename='[prog].[ProgressNotes]',
		@tablenamelog='[prog].[ProgressNotesLog]',
		@Screen=@screen,
		@uniquekey='ProgressNotesId',
		@Ids=@Ids, --it is dynamic ids 
		@isClient=1,
		@Action='U' --it is action 
END TRY
BEGIN CATCH
END CATCH
select @newid as ProgressNotesId;
End