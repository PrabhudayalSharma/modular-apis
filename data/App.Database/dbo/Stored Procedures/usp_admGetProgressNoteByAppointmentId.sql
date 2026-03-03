/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to get progress Note for appointment id
Description   : dbo.usp_admGetProgressNoteByAppointmentId 1,669
*/
Create   procedure dbo.usp_admGetProgressNoteByAppointmentId
  @OrganizationId INT,
  @AppointmentId INT
as
Begin
select distinct   
   ProgressNotesId ,  ProgressNoteTypeId ,cast(1 as bit) IsNoteAvailable,
   ProviderId,   pn.Status ,  pn.IsDeleted,isnull(apt.isCheckIn,0) isCheckIn  ,apt.AppointmentId
   from prog.ProgressNotes pn inner join pat.ClientAppointments apt
on pn.AppointmentId=apt.AppointmentId
and pn.AppointmentId= @AppointmentId and pn.OrganizationId=@OrganizationId
End