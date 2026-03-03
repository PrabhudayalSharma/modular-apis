CREATE    procedure [dbo].[usp_apt_getAppointmentRecords]
@OrganizationId int,
@PageNumber INT   =1 ,
@PageSize INT    =10,
@SortColumn VARCHAR(100) = 'LastModifiedOn' ,   
@SortOrder VARCHAR(10) = ''  ,
@ClientId int=0,
@MemberId int=0,
@Locationid int=0,
@StartDate datetime2 =null,
@Enddate datetime2 =null,
@type int=0,
@UserId int=1
as
begin
Set Nocount on  
Set Transaction Isolation Level Read Uncommitted;
declare @currentdate datetime2 =getutcdate(),@timezone varchar(10)
select @timezone =timezone from org.OrgFacilitySetupLocations
where (OrgFacilitySetupLocationsId =@LocationId or @LocationId=0)

set @timezone=isnull(@timezone,'pst')

--print(@timezone)



select * from(
select 
apt.AppointmentId,
apt.ClientId,
  dbo.udf_DateTimeWithTimezone(apt.StartDate ,@timezone ) AppointmentDate,
 format(dbo.udf_DateTimeWithTimezone(apt.StartTime ,@timezone) ,'hh:mm tt')StartTime,
 format(dbo.udf_DateTimeWithTimezone(apt.EndTime ,@timezone ),'hh:mm tt') EndTime ,
 ci.FirstName,
 ci.lastname,
 ci.PreferredName,
 isnull(ci.EmailId,cci.PrimaryEmail) Email,
  ci.ImageUrl,
  cci.Phone,
  ci.OrganizationId,
 mi.OrgMemberId OrgMemberId,
 p.CPTCode,
 apt.LocationId,
isnull(mi.firstname,'')+space(1)+ isnull(mi.MiddleName,'') +space(1)+ isnull(mi.lastname,'') Therapist,
apt.IsRecurring,
apt.RecurringAppointmentId,
apt.IsNonPatient,
 apt.[LastModifiedOn],
 isnull(@timezone,'pst') timezone,
 apt.isPrimeToBill,
 apt.groupId,
 apt.StatusId,
COUNT(apt.AppointmentId) OVER () AS TotalRecords 
 from 
 pat.ClientAppointments apt inner join VW_ClientInfo ci   on 
 apt.ClientId=ci.ClientId and ci.OrganizationId=@OrganizationId
 and (@ClientId=0 or apt.ClientId=@ClientId)
and (@MemberId=0 or apt.OrgMemberId=@MemberId)
and (@Locationid=0 or apt.Locationid=@Locationid)
left join VW_ClientContactInfo cci on ci.clientid=cci.clientid   and cci.ContactTypeId=1
left join [org].OrgMemberInfo mi on mi.OrgMemberId= apt.OrgMemberId
left join [org].[Procedure] p  on apt.AppointmentTypeId=p.ProcedureAppointmentId
where  ci.OrganizationId=@OrganizationId  and 
((@type =0 and apt.StartDate>= @currentdate and isnull(p.IsCancelNote ,0)=0 and apt.IsDeleted = 0 ) or @type<>0 ) and
((@type =1 and apt.StartDate< @currentdate and isnull(p.IsCancelNote ,0)=0  and apt.IsDeleted = 0) or @type<>1) and
((@type =2 and apt.IsActive=0  and apt.IsDeleted = 1 ) or @type<>2) and--p.IsCancelNote=1
 apt.isNonPatient = 0  and 
(@ClientId=0 or apt.ClientId=@ClientId)and
 (@MemberId=0 or apt.OrgMemberId=@MemberId) and
(
(apt.StartDate >=dbo.udf_GetUtcDateTimeByTimezone(@StartDate, isnull(@timezone,'pst')) 
and apt.StartDate <=dbo.udf_GetUtcDateTimeByTimezone(@Enddate, isnull(@timezone,'pst')) )
or 
@StartDate is null and   @Enddate is null
))t
ORDER BY  
(CASE WHEN @sortcolumn = 'FirstName' AND @sortorder = 'asc' THEN  FirstName  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'FirstName'   AND @sortorder = 'desc' THEN  FirstName  END  ) DESC ,
(CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'asc'  THEN   Email  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'desc'  THEN   Email END ) DESC  , 
(CASE WHEN @sortcolumn = 'phone' AND @sortorder = 'asc'  THEN   phone  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'phone' AND @sortorder = 'desc'  THEN   phone END ) DESC  , 
(CASE WHEN @sortcolumn = 'CPTCode' AND @sortorder = 'asc'  THEN   CPTCode  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'CPTCode' AND @sortorder = 'desc'  THEN   CPTCode END ) DESC  , 
(CASE WHEN @sortcolumn = 'date' AND @sortorder = 'asc'  THEN   AppointmentDate  END ) ASC  ,  
(CASE WHEN @sortcolumn = 'date' AND @sortorder = 'desc'  THEN   AppointmentDate END ) DESC  , 
(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN LastModifiedOn  END ) DESC    
offset @pagesize * (@pagenumber - 1) ROWS    
FETCH NEXT @pagesize ROWS ONLY;

end