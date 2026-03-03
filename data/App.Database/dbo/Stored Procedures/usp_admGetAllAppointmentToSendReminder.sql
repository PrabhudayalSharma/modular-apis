-- =============================================
-- Author:		Girish  S
-- Create date: 
-- Description:	Get All Upcoming Appointments and provider info,
-- =============================================
CREATE    PROCEDURE [dbo].[usp_admGetAllAppointmentToSendReminder]
@OrganizationId int,
@ClientId int=0 ,
@UserId int=0,
@IpAddress varchar(100)='',
@AppointmentId int=0
AS
BEGIN
Set Nocount On
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
 declare @currendate datetime2 =getutcdate();
 --Declare @AppointmentId int=0

 if (@ClientId>0)
 Begin
  select top 1 @AppointmentId=AppointmentId from [pat].[ClientAppointments] where ClientId=@ClientId
  and CreatedBy=@UserId and convert(varchar(10),CreatedOn,101)=convert(varchar(10),@currendate,101)
  and CreatedIpAddress =@ipaddress 
  order by CreatedOn desc

  set @AppointmentId=(  case when @AppointmentId=0 then -1 else @AppointmentId end)
 End

select    distinct
isnull(loc.timezone,'pst') Timezone,
	--datediff(dd, dbo.udf_DateTimeWithTimezone(@currendate ,isnull(loc.timezone,'pst') ), 
	--dbo.udf_DateTimeWithTimezone(aca.StartDate ,isnull(loc.timezone,'pst') )),
 --dbo.udf_DateTimeWithTimezone(@currendate ,isnull(loc.timezone,'pst') ), 
	--dbo.udf_DateTimeWithTimezone(aca.StartDate ,isnull(loc.timezone,'pst') ),
	 aca.IsDeleted, pc.PatientReminder, aca.AppointmentId,
	 dbo.udf_DateTimeWithTimezone(aca.StartDate ,isnull(loc.timezone,'pst') )StartDate,
     dbo.udf_DateTimeWithTimezone(aca.StartTime ,isnull(loc.timezone,'pst') )StartTime,
     dbo.udf_DateTimeWithTimezone(aca.EndTime ,isnull(loc.timezone,'pst') ) EndTime ,
		  --      aca.StartDate,
				--aca.StartTime as StartTime, 
	 aca.LocationID , 
	 aminfo.FirstName +' '+ aminfo.LastName as providerName ,
	 fsi.Phone as FacilitiePhone,
	 convert(nvarchar, CAST(dbo.udf_DateTimeWithTimezone(aca.StartTime ,isnull(loc.timezone,'pst') ) as time),100) [time],
	 dbo.udf_DecryptText(acc.guid,acc.PrimaryEmail) PrimaryEmail,
	 dbo.udf_DecryptText(acc.guid,acc.SecondaryEmail) SecondaryEmail,
	 dbo.udf_DecryptText(acc.guid,acc.Phone)  as PrimaryPhone,
	 dbo.udf_DecryptText(acc.guid,acc.SecondaryPhone) SecondaryPhone,
	 dbo.udf_DecryptText(cli.guid,cli.FirstName ) FirstName 
	,dbo.udf_DecryptText(cli.guid,cli.LastName ) LastName,				
	 loc.Phone as PracticePhone,
	 acc.AppointmentRemindersId  PreferenceId,
	 aca.isSentReminderMail as isSentReminderMail ,
	 aca.isSentSMS as isSentSMS
         from    [pat].[ClientAppointments] aca
         Inner join  [org].[OrgMemberInfo] aminfo on aminfo.OrgMemberId= aca.OrgMemberId
		 and aca.StartDate>=@currendate and aca.IsDeleted = 0 and aca.isactive=1 
		 and aca.OrganizationId=  @OrganizationId
		 inner join [org].[OrgMemberContactInfo] amcinfo on amcinfo.OrgMemberId = aminfo.OrgMemberId
		 Inner join [pat].[ClientInfo] cli on cli.clientId = aca.ClientId
		 inner join [pat].[ClientContactInfo]  acc on acc.clientId = aca.ClientId and acc.ContactTypeId=1
		 Inner join  [org].[Procedure] pc on pc.ProcedureAppointmentId = aca.AppointmentTypeId
	 left join [org].[OrgFacilitySetupLocations] loc on loc.OrgFacilitySetupLocationsId = aca.LocationID
	 left join  [org].[OrgFacilitiesSetupInfo]  fsi on fsi.OrgFacilitiesSetupId = loc.OrgFacilitiesSetupId
	 	where aca.IsDeleted = 0 and aca.isactive=1 and pc.PatientReminder=1     and aca.isNonPatient = 0 
		and  acc.IsDeleted = 0 and  
		     (aca.isSentReminderMail = 0 or aca.isSentSMS = 0) 
			and ((aca.AppointmentId=@AppointmentId and  @AppointmentId<>0) or 
			(@AppointmentId=0			
		 and (datediff(dd, dbo.udf_DateTimeWithTimezone(@currendate ,isnull(loc.timezone,'pst') ), dbo.udf_DateTimeWithTimezone(aca.StartDate ,isnull(loc.timezone,'pst') )) 
		 in (select item from dbo.SplitString(
		 case when DATENAME(WEEKDAY, dbo.udf_DateTimeWithTimezone(@currendate ,isnull(loc.timezone,'pst') ))='Friday' then '2,3' else '2' end 
		 ,',')))
		))
		order by startdate	

		

END