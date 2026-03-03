
CREATE    procedure [dbo].[usp_CheckDataExist]  
@type varchar(50)='',  
@OrganizationId int=0,
@value varchar(1000)=''
as  
begin  
set nocount on;  
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;  
if ( PATINDEX('%|MRN|%', '|' + @type + '|') > 0)   
select dbo.udf_DecryptText(GUID,MRN) as MRN from pat.ClientInfo where dbo.udf_DecryptText(GUID,MRN)=@value ;    

end