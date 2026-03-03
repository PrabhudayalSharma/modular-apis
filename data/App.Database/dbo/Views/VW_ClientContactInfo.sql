create   view VW_ClientContactInfo
as

select ClientContactInfoId,
ClientId,
ContactTypeId,
dbo.udf_DecryptText(guid,Phone) Phone,
PreferenceId,
dbo.udf_DecryptText(guid,PrimaryEmail) PrimaryEmail,
dbo.udf_DecryptText(guid,SecondaryEmail) SecondaryEmail,
AppointmentRemindersId,
IsActive,
IsDeleted,
dbo.udf_DecryptText(guid,SecondaryPhone) SecondaryPhone,
SecondaryContactTypeId,
VersionId
Guid from pat.ClientContactInfo  where isdeleted=0 and isactive=1