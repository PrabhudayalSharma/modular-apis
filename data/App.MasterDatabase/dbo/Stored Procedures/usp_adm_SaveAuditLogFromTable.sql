CREATE     procedure [dbo].[usp_adm_SaveAuditLogFromTable]  
@tablename varchar(200),  
@Screen varchar(200),  
@oldvalues NVARCHAR(MAX) ,  
@newvalues NVARCHAR(MAX) ,  
@uniquekey NVARCHAR(200),  
@UserId int=1,  
@IpAddress NVARCHAR(200)=''  
  
as  
Begin  
Set NoCount On  
  
SET @tablename=substring(@tablename,charindex('.',@tablename)+1,len(@tablename));  
SET @tablename=replace(@tablename,'[','')  
SET @tablename=replace(@tablename,']','')  
  
Declare @AuditLogTableId int,@CurrentDate datetime2=getutcdate();  
select @AuditLogTableId =AuditLogTableId from [dbo].[AuditLogTable] where   
TableName = @tablename  and TableName not like '%log%';  
  
  
Declare @tbloldvalues table  
(  
[key]  varchar(200),  
[value] nvarchar(max)  
)  
  
Declare @tblnewvalues table  
(  
[key]  varchar(200),  
[value] nvarchar(max)  
)  
insert into @tbloldvalues  
SELECT [key] ,[value]   FROM OPENJSON(@oldvalues);  
insert into @tblnewvalues  
SELECT [key] ,[value]  FROM OPENJSON(@newValues);  
  
  
  
  
declare   @min int, @max int,@tempoldvalues nvarchar(max),@tempnewvalues nvarchar(max),  
@primarykey int,@clientid int,@createddate datetime2,@primaryoldkey int;  
select @min=min([key]),@max =max ([key]) from @tblnewvalues  
  
  
while @min<=@max  
begin  
set @tempnewvalues='[]';  
set @tempoldvalues='[]';  
set @primarykey=0;  
set @primaryoldkey=0;  
select @tempnewvalues =[value] from @tblnewvalues where [key]=@min;  
select @tempoldvalues =[value] from @tbloldvalues where [key]=@min;  
select @primarykey=value  FROM OPENJSON(@tempnewvalues)  where [key]=@uniquekey;  
select @primaryoldkey=value  FROM OPENJSON(@tempoldvalues)  where [key]=@uniquekey;  
select @clientid=value  FROM OPENJSON(@tempnewvalues)  where [key]='ClientId';  
  
if(@tempoldvalues<>'[]' and @primaryoldkey<>0 and @primaryoldkey=@primarykey)  
Begin  
  
insert into dbo.[AuditLogs]  
  (OldValue,NewValue,Action,AuditLogColumnId,  
  ClientId,CreatedBy,userType,CreatedOn,ScreenName,  
  EncryptionCode,AccessedToDelete,ParentInfo,IPAddress,  
  OrganizationID,LoginAttempt,OrganizationsOrganizationId,TablePkId)  
SELECT b.value,a.value,'Modify',lg.AuditLogColumnId,@clientid,@UserId,1,@CurrentDate,@Screen,  
null ,null ,null ,@IpAddress as m,1 as n,'Success' as o,null as p , @primarykey as q  
FROM OPENJSON(@tempnewvalues)  a inner join  
OPENJSON(@tempoldvalues) b on  a.[key] COLLATE SQL_Latin1_General_CP1_CI_AS=b.[key] COLLATE SQL_Latin1_General_CP1_CI_AS  
inner join [dbo].[AuditLogColumn] lg on lg.[ColumnName] COLLATE SQL_Latin1_General_CP1_CI_AS= a.[key] COLLATE SQL_Latin1_General_CP1_CI_AS  
and ColumnName not in('VersionId','Guid','IsDeleted','IsActive','DeletedBy','DeletedOn','LastModifiedBy','LastModifiedOn','LastModifiedIpAddress','CreatedBy','CreatedOn','CreatedIpAddress','UpdatedDate', 'UpdatedBy' ,'DeletedIpAddress','DeletedDate')  
and  AuditLogTableId=@AuditLogTableId  
where  AuditLogTableId=@AuditLogTableId  
and isnull(a.value,'')<>isnull(b.value,'')  
--;  
end  
else  
begin  
  
insert into dbo.[AuditLogs]  
  (OldValue,NewValue,Action,AuditLogColumnId,  
  ClientId,CreatedBy,userType,CreatedOn,ScreenName,  
  EncryptionCode,AccessedToDelete,ParentInfo,IPAddress,  
  OrganizationID,LoginAttempt,OrganizationsOrganizationId,TablePkId)  
SELECT null,a.value,'Create',lg.AuditLogColumnId,@clientid,@UserId,1,@CurrentDate,@Screen,  
null ,null ,null ,@IpAddress as m,1 as n,'Success' as o,null as p , @primarykey as q  
FROM OPENJSON(@tempnewvalues)  a  
inner join [dbo].[AuditLogColumn] lg on lg.[ColumnName] COLLATE SQL_Latin1_General_CP1_CI_AS= a.[key] COLLATE SQL_Latin1_General_CP1_CI_AS  
and ColumnName not in('VersionId','Guid','IsDeleted','IsActive','DeletedBy','DeletedOn','LastModifiedBy','LastModifiedOn','LastModifiedIpAddress','CreatedBy','CreatedOn','CreatedIpAddress','UpdatedDate', 'UpdatedBy' ,'DeletedIpAddress','DeletedDate')  
and  AuditLogTableId=@AuditLogTableId  
where  AuditLogTableId=@AuditLogTableId and isnull(a.value,'')<>''  
end  
set @min=@min+1  
end  
  
  
End