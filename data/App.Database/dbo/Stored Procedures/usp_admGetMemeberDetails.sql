CREATE   procedure [dbo].[usp_admGetMemeberDetails]
@OrgMemberId int,
@OrganizationId int

as
begin
Set Nocount on
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

select  OrgMemberId = am.OrgMemberId,
OrganizationId = am.OrganizationId,
HasPortalAccess = am.HasPortalAccess,
ImageUrl = am.ImageUrl,
SignatureUrl = am.SignatureUrl,
DateOfBirth = am.DateOfBirth,
DisplayName = am.DisplayName,
FirstName = am.FirstName,
LastName = am.LastName,
IsClinicalMember = am.IsClinicalMember,
MiddleName = am.MiddleName,
UserName = am.UserName,
[Password] = [dbo].[udf_DecryptText](u.guid,u.[Password]) ,
SuffixId = am.SuffixId,
TaxIdOrSSN = am.TaxIdOrSSN,
SignatureOnFile = am.SignatureOnFile,
Notes = am.Notes,
InsuranceCompany = am.InsuranceCompany,
UserId = am.UserId ,
 OrgEmail = isnull(mc.OrgEmail,''),
 PersonalEmail =isnull( mc.PersonalEmail,''),
   PhoneNo = isnull(mc.PhoneNumber,''),
  [Address] = isnull( mc.StreetAddress,''),
  UserTimeZone=isnull(U.UserTimeZone,'PST'),
  AssignedRoleId=isnull(AssignedRoleId,0)
from [org].OrgMemberInfo am 
left Join org.[User] U on  am.UserId=u.UserId
left join org.OrgMemberContactInfo mc on am.OrgMemberId=mc.OrgMemberId
where am.OrgMemberId=@OrgMemberId and  am.OrganizationId=@OrganizationId and am.IsActive=1 
and am.IsDeleted=0;


select OrgMemberEducationAndCredId = edu.OrgMemberEducationAndCredId,
OrgMemberId = edu.OrgMemberId,
Degree = edu.Degree,
Credentials = edu.[Credentials],
CAQHid = edu.CAQHid,
NPI = edu.NPI,
StateLicense = edu.StateLicense,
StateLicenseStateId = edu.StateLicenseStateId,
SLExpirationDate = edu.SLExpirationDate,
StateLicense2 = edu.StateLicense2,
StateLicenseStateId2 = edu.StateLicenseStateId2,
SLExpirationDate2 = edu.SLExpirationDate2,
DEA = edu.DEA,
DEAExpirationDate = edu.DEAExpirationDate,
CDS = edu.CDS,
CDSEXpirationDate = edu.CDSEXpirationDate,
BoardAffiliationName = edu.BoardAffiliationName,
BoardID = edu.BoardID,
BoardExpirationDate = edu.BoardExpirationDate,
BoardAffiliationName2 = edu.BoardAffiliationName2,
BoardID2 = edu.BoardID2,
BoardExpirationDate2 = edu.BoardExpirationDate2 from [org].OrgMemberEducationAndCred edu
where OrgMemberId=@OrgMemberId   and isactive=1 and isdeleted=0



--OrgMemberEducationAndCred

select  OrgMemberContactInfoID = data.OrgMemberContactInfoID,
 OrgMemberId = data.OrgMemberId,
 StreetAddress = data.StreetAddress,
 City = data.City,
 StateId = data.StateId,
 ZipCode = data.ZipCode,
 PhoneNumber = data.PhoneNumber,
 OrgEmail = data.OrgEmail,
 PersonalEmail = data.PersonalEmail,
 DateOfHire = data.DateOfHire,
 Role = data.Role,
 IncidentToSupervisor = data.IncidentToSupervisor from  [org].OrgMemberContactInfo data  
 where OrgMemberId=@OrgMemberId and isactive=1 and isdeleted=0;

 select  OrgMemberId = data.OrgMemberId,
 LocationId = data.LocationId,
 Location = data.Location from  [org].OrgMemberContactInfoLocation  data 
 where OrgMemberId=@OrgMemberId and isactive=1 and isdeleted=0;

 --select * from [org].OrgMemberContactInfoLocation
 
 select ms.SpecialityID as SpecialityId,
  m.SpecialityName as SpecialityName from [mst].MasterSpecialitys m inner join  [org].OrgMembersSpeciality ms
 on m.SpecialityID=ms.SpecialityID
 where ms.OrgMemberUserId=@OrgMemberId and ms.isactive=1 and ms.isdeleted=0;

 select  ServiceId = ms.ServiceId,
 ServiceName = m.ServiceName from [mst].MasterServices m inner join  [org].OrgMembersServices ms 
 on m.ServiceId=ms.ServiceId
  where ms.OrgMemberUserId=@OrgMemberId and ms.isactive=1 and ms.isdeleted=0;
 
end