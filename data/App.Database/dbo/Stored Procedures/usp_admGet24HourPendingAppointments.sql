Create   procedure dbo.usp_admGet24HourPendingAppointments
@OrganizationId int, 
--@MemberId int, 
@ClientId int
as
Begin
Set Nocount On
declare @date datetime2= DateAdd(dd,1,getUtcDate());

select
 apt.AppointmentId ,
 apt.ClientId ,
 pn.ProgressNotesId ProgressNoteId ,
 pn.ProgressNoteTypeId ,
 dbo.udf_DateTimeWithTimezone(apt.StartDate ,  isnull(l.timezone,'pst')  )  AppointmentDate ,
  dbo.udf_DateTimeWithTimezone(apt.Starttime ,  isnull(l.timezone,'pst')  )  AppointmentStartTime,
 dbo.udf_DateTimeWithTimezone(apt.EndTime ,  isnull(l.timezone,'pst')  )  AppointmentEndTime,
 --null ProviderId ,
 tp.ProcedureId +''+isnull(' ,'+tp.Description,'') AppointmentType ,
0 ProgressNoteStatusId,--no reference found
  pn.Status ProgressNoteStatus,
apt.LocationId ,
  apt.AppointmentTypeId 
 from [pat].ClientAppointments apt 
inner join org.[Procedure] tp on apt.AppointmentTypeId=tp.ProcedureAppointmentId and apt.ClientId=@ClientId
and apt.Starttime<=@date
left join org.OrgFacilitySetupLocations  l on apt.LocationID=l.OrgFacilitySetupLocationsId
inner join prog.ProgressNotes pn
on apt.AppointmentId=pn.AppointmentId and apt.ClientId=@ClientId and  pn.Status = 'Pending' 
and apt.isdeleted=0 and apt.isactive=1 and pn.isdeleted=0 and pn.isactive=1
and pn.OrganizationId=apt.OrganizationId and apt.OrganizationId =@OrganizationId
order by AppointmentDate,AppointmentStartTime


End