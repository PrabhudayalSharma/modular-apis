/*
Author        : Lakshay K.
Created Date  :
Modified Date :
Purpose       : to get progress Note for progress note id
Description   : dbo.usp_admGetProgressNoteById 1,669
*/
CREATE     procedure [dbo].[usp_admGetProgressNoteById]
  @OrganizationId INT,
  @ProgressNoteId INT
as
Begin
select distinct   
   *
   from prog.ProgressNotes pn
   where pn.OrganizationId=@OrganizationId
End