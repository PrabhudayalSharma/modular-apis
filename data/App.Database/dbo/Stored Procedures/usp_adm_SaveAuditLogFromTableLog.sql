/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to save audit log from table & resepective table log
Description   :
*/
Create   procedure dbo.usp_adm_SaveAuditLogFromTableLog
(
 @tablename varchar(200),
 @tablenamelog varchar(200),
 @Screen varchar(200),
 @uniquekey varchar(300) ='',--id for record
 @Ids varchar(max),
 @isClient varchar(1) ='0',
 @Action varchar(1)='I'
)
as
begin
Set NoCount On
Declare @AuditLogTableId int;
select @AuditLogTableId =AuditLogTableId from [org].[AuditLogTable] where 
TableName=@tablename;


Declare @temp table
(
id int identity(1,1),
columname varchar(300),
AuditLogColumnId varchar(300)
)

Create table #temp
(
old varchar(max),
new varchar(max),
AuditLogColumnId  int
)
if (@Action<>'D')
Begin
insert into @temp(columname,AuditLogColumnId)
select CAST(ColumnName AS VARCHAR),AuditLogColumnId from 
[org].[AuditLogColumn] lg where  AuditLogTableId=@AuditLogTableId
and ColumnName not in('VersionId','Guid','IsDeleted','IsActive','DeletedBy','DeletedOn','LastModifiedBy','LastModifiedOn','LastModifiedIpAddress','CreatedBy','CreatedOn','CreatedIpAddress')
order by AuditLogColumnId
End
Else
Begin
insert into @temp(columname,AuditLogColumnId)
select CAST(ColumnName AS VARCHAR),AuditLogColumnId from 
[org].[AuditLogColumn] lg where  AuditLogTableId=@AuditLogTableId
and ColumnName  in('IsDeleted','DeletedBy','DeletedOn','IsActive')
order by AuditLogColumnId
Set @Action='U';
End
declare @min int ,@max int ,@columnname varchar(300),@AuditLogColumnId varchar(20)
select  @min=min(id),@max =max(id) from @temp;


while @min<=@max
begin
select @columnname=columname,@AuditLogColumnId =cast(isnull(AuditLogColumnId,0) as varchar(20)) from  @temp where id=@min
if(@Action='I')
Begin
exec('
insert into Org.[AuditLogs]
		(OldValue,NewValue,Action,AuditLogColumnId,
		ClientId,CreatedBy,userType,CreatedOn,ScreenName,
		EncryptionCode,AccessedToDelete,ParentInfo,IPAddress,
		OrganizationID,LoginAttempt,OrganizationsOrganizationId,TablePkId)
select null as a ,isnull('+@columnname+',space(0)) as b,''Create'' as c,'+ @AuditLogColumnId +' d 
, (case when '''+@isClient+'''=''1'' then ClientId else null end)  as e,
CreatedBy  as f,1  as g,CreatedOn as h,'''+@Screen+''' as i,null as j,null as k,null as l,CreatedIpAddress as m,1 as n,''Success'' as o,null as p 
, a.'+ @uniquekey+' as q
from  '+@tablename+'
where  isnull('+@columnname+',space(0)) <> space(0) and '+ @uniquekey+' in('+@Ids+') and versionid=1 
')

End
Else if(@Action='U')
Begin
exec('
insert into Org.[AuditLogs]
		(OldValue,NewValue,Action,AuditLogColumnId,
		ClientId,CreatedBy,userType,CreatedOn,ScreenName,
		EncryptionCode,AccessedToDelete,ParentInfo,IPAddress,
		OrganizationID,LoginAttempt,OrganizationsOrganizationId,TablePkId)
Select distinct isnull(b.'+@columnname+',space(0)) as a ,isnull(a.'+@columnname+',space(0)) as b,''Update'' as c,'+  @AuditLogColumnId  +' d 
,(case when '''+@isClient+'''=''1'' then a.ClientId else null end)  as e,isnull(a.LastModifiedBy,a.CreatedBy)  as f,1  as g,isnull(a.LastModifiedOn,a.CreatedOn)  as h,'''+@Screen+''' as i,null as j,null as k,null as l,a.LastModifiedIpAddress as m,1 as n,''Success'' as o,null as p 
, a.'+ @uniquekey+' as q from  '+@tablename+' a 
left join '+@tablenamelog+'  b on a.'+ @uniquekey+'=b.'+ @uniquekey+'  and a.versionid=isnull(b.versionid,0)+1
where a.'+ @uniquekey+' in('+@Ids+')  
and isnull(b.'+@columnname+',space(0))<>isnull(a.'+@columnname+',space(0))  and a.versionid=isnull(b.versionid,0)+1

')

End
set @min=@min+1
end
end