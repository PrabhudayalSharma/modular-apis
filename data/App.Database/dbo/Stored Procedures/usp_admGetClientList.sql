/*  
Author        : Girish S.  
Created Date  :  
Modified Date :  
Purpose       : to get client list  
Description   : dbo.usp_admGetClientList 1,0,0,''  
*/  
Create    procedure dbo.usp_admGetClientList  
  @OrganizationId INT,    
  @MemberId int=0,  
  @ClientId int=0,  
  @SearchText Varchar(50) = '0',  
  @UserId int  =1  
as  
Begin  
Set Nocount On  
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;  
declare  @Typeid int=0  
select @Typeid= roleid from org.[user] where userid=@UserId  
  
if @SearchText='0'
begin
set @SearchText=''
end

select * from (  
select    
  distinct 
  isnull(dbo.udf_DecryptText(c.guid,c.FirstName),'')+space(1)+isnull(dbo.udf_DecryptText(c.guid,c.LastName),'')   text,
     c.ClientId   value,
  c.ClientId,    
isnull(dbo.udf_DecryptText(c.guid,c.FirstName),'') as FirstName,    
isnull(dbo.udf_DecryptText(c.guid,c.LastName),'') as LastName,    
isnull(dbo.udf_DecryptText(c.guid,c.PreferredName),'')as PreferredName ,    
isnull(dbo.udf_DecryptText(c.guid,c.MiddleInitail),'') as MiddleInitail,    
isnull(dbo.udf_DecryptText(c.guid,c.MRN),'') MRN,    
isnull(dbo.udf_DecryptText(c.guid,c.DOB),'') DOB  ,  
pa.TherapistId  
  from pat.ClientInfo c  
     left   join pat.PracticeAssignment pa  
  on c.ClientId=pa.ClientId   
 where c.IsDeleted=0 and c.IsActive=1 and c.OrganizationId=@OrganizationId  
 and   
 1=(case when c.IsLock =1 then   
 case when (pa.TherapistId=@UserId or pa.PrescribingClinicianId=@UserId  
 or @Typeid=2 ) then 1 else 0 end  
 else 1 end)  
 and (  c.ClientId=@ClientId or @ClientId=0)  
 and (  pa.TherapistId=@MemberId or pa.PrescribingClinicianId=@MemberId or @MemberId=0)  
 ) t  
 where (@SearchText='' or  FirstName+space(1)+LastName like '%'+ @SearchText +'%')  
Order by FirstName  
End