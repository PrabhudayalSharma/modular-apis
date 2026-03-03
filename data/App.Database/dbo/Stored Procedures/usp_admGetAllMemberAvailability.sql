Create    procedure [dbo].[usp_admGetAllMemberAvailability]
@PageNumber int,
@PageSize int,
@SearchText varchar(100)='',
@OrganizationId int
as
begin
Set Nocount on
Set Transaction Isolation Level Read Uncommitted;
select 
 OrgMemberAvailabilityId,
ma.OrgMemberUserId ,
DayId,
    dbo.udf_DateTimeWithTimezone(ma.StartTime ,isnull(l.timezone,'pst') )StartTime,
    dbo.udf_DateTimeWithTimezone(ma.EndTime ,isnull(l.timezone,'pst') ) EndTime ,
ReasonId ,
  LocationId ,
  isnull(l.LocationName,'') Location,
 Date ,
Duration ,
 isAvailable,
 @OrganizationId OrganizationId,
  case when dayid>0 then 'DayAvailability' else 
 case when isAvailable=1 then 'Availability' else 'UnAvailability' end  
 end as type
 from
 [org].OrgMemberInfo m inner join  
 [org].OrgMemberAvailability ma  on m.OrgMemberId=ma.OrgMemberUserId
 and m.OrganizationId=@OrganizationId
 left join org.OrgFacilitySetupLocations l
 on ma.LocationId=l.OrgFacilitySetupLocationsId
 where  ma.isactive=1 and ma.isdeleted=0 order by dayid,isAvailable 
 --and (@SearchText<>'' 

 --)
 offset @PageSize * (@PageNumber - 1) ROWS  
FETCH NEXT @PageSize ROWS ONLY; 
end