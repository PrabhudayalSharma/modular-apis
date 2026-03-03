
/*      
Author        : Girish S.      
Created Date  :      
Modified Date :      
Purpose       : to save/approve/delete the organization request       
Description   : New request: status 'Inprogress' with requtesttype new       
                Approve request   : status 'Approved' with requtesttype new       
*/      
create       procedure [dbo].[usp_admSaveOrganizationRequestDetails]      
@RequestID int =0,      
@OrganizationName nvarchar (100) =null,      
@Address1 nvarchar (200) =null,      
@Address2 nvarchar (200)= NULL,      
@ApartmentNumber nvarchar (20) =NULL,      
@City nvarchar (100) =NULL,      
@State nvarchar (100) =NULL,      
@CountryName  nvarchar (100) =NULL,      
@CountryID int  =NULL,      
@StateID int = NULL,      
@Zip nvarchar (20)= NULL,
@ZipExtension nvarchar (20)= NULL,
@Latitude float  =NULL,      
@Longitude float = NULL,      
@Description nvarchar (1000)= NULL,      
@Email nvarchar (250)=null,      
@Favicon nvarchar (max)= NULL,      
@Phone nvarchar (20) =NULL,      
@Fax nvarchar (40) =NULL,      
@Logo nvarchar (max) =NULL,      
@ContactPersonFirstName nvarchar (50) =NULL,      
@ContactPersonLastName nvarchar (50) =NULL,      
@ContactPersonMiddleName nvarchar (50) =NULL,      
@ContactPersonPhoneNumber nvarchar (15)= NULL,      
@RequestType varchar (20) ='New',      
@OrganizationId int = NULL,      
@PlanId int  =NULL,      
@ClientCount int  =NULL,      
@Status varchar (20)= 'InProgress',      
@UserId int  =NULL,       
@IsActive bit=1,      
@IsDeleted bit=0,       
@Businessname NVARCHAR(200)='',       
@DatabaseDetailId int=0,      
@UserName NVARCHAR(100)='',             
@Password NVARCHAR(200)='',      
@IpAddress NVARCHAR(200)='',     
@UserTimeZone NVARCHAR(3)='',  
@Action varchar(1)='A' ,
@ScreenName varchar(300)
as      
Begin      
set nocount on      
Declare @CurrentDate datetime2=getutcdate();      
DECLARE @guid UNIQUEIDENTIFIER;       
Declare @OldOrganizationName nvarchar (100) ,      
@OldAddress1 nvarchar (200) ,      
@OldAddress2 nvarchar (200)= NULL,      
@OldApartmentNumber nvarchar (20) =NULL,      
@OldCity nvarchar (100) =NULL,      
@OldState nvarchar (100) =NULL,      
@OldCountryName  nvarchar (100) =NULL,      
@OldCountryID int  =NULL,      
@OldStateID int = NULL,      
@OldZip nvarchar (20)= NULL,      
@OldLatitude float  =NULL,      
@OldLongitude float = NULL,      
@OldDescription nvarchar (1000)= NULL,      
@OldEmail nvarchar (250),      
@OldFavicon nvarchar (max)= NULL,      
@OldPhone nvarchar (20) =NULL,      
@OldFax nvarchar (40) =NULL,      
@OldLogo nvarchar (max) =NULL,      
@OldContactPersonFirstName nvarchar (50) =NULL,      
@OldContactPersonLastName nvarchar (50) =NULL,      
@OldContactPersonMiddleName nvarchar (50) =NULL,      
@OldContactPersonPhoneNumber nvarchar (15)= NULL,      
@OldRequestType varchar (20) ='New',      
@OldOrganizationId int = NULL,      
@OldPlanId int  =NULL,      
@OldClientCount int  =NULL,      
@OldStatus varchar (20)= 'InProgress',      
@OldUserId int  =NULL,       
@OldIsActive bit=1,      
@OldIsDeleted bit=0,       
@OldBusinessname NVARCHAR(200)='',       
@OldDatabaseDetailId int=0,      
@OldUserName NVARCHAR(100)='',             
@OldPassword NVARCHAR(200)='',      
@OldIpAddress NVARCHAR(200)='',  
@OldUserTimeZone NVARCHAR(3)=''  

--H
DECLARE @oldOrgReq NVARCHAR(MAX) ='',@newOrgReq NVARCHAR(MAX) ='',
        @oldOrgvalues NVARCHAR(MAX) ='',@oldOrgDetailsvalues NVARCHAR(MAX) ='',
        @newOrgvalues NVARCHAR(MAX) ='',@newOrgDetailsvalues NVARCHAR(MAX) ='';
      
select @StateID= StateId from dbo.MasterState where StateName= @State      
and isnull(@StateID,0)=0;      
select @CountryID= CountryID from dbo.MasterCountries where CountryName= @CountryName      
and isnull(@CountryID,0)=0;      
      
      
BEGIN TRY      
BEGIN TRANSACTION;      
BEGIN      
      
if (isnull(@CountryID,0)=0 and isnull(@CountryName,'')<>'')      
begin      
insert into dbo.MasterCountries(CountryName,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)      
select @CountryName,@UserId,@CurrentDate,@IpAddress,1,0;      
select @CountryID=CountryID from dbo.MasterCountries where CountryName=@CountryName      
      
set @CountryID= IDENT_CURRENT('MasterCountries');      
end      
      
if (isnull(@StateID,0)=0 and isnull(@State,'')<>'')      
begin      
insert into dbo.MasterState(StateName,StateShortName ,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)      
select @State,'',@UserId,@CurrentDate,@IpAddress,1,0;      
      
set @StateID= IDENT_CURRENT('MasterState');      
end      
      
      
if not exists (select top 1 CityName from dbo.MasterCity where CityName=isnull(@City,''))      
begin      
insert into dbo.MasterCity(CityName,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted)      
select @city,@UserId,@CurrentDate,@IpAddress,1,0;      
      
end      
      
      
      
if (@action='A')      
Begin      
 if not exists (select top 1 RequestID from [dbo].[OrganizationRequest]      
 where OrganizationName=@OrganizationName      
 and Email=@Email and City= @City      
 )      
 Begin      
  insert into [dbo].[OrganizationRequest]      
  (OrganizationName,Address1,Address2,ApartmentNumber,      
  City,CountryID,StateID,Zip,Latitude,Longitude,      
  Description,Email,Favicon,Phone,Fax,IsActive,      
  IsDeleted,Logo,ContactPersonFirstName,ContactPersonLastName,      
  ContactPersonMiddleName,ContactPersonPhoneNumber,RequestType,OrganizationId,      
  PlanId,ClientCount,Status,CreatedBy,CreatedDate,UserTimeZone)      
  select       
  @OrganizationName,@Address1,@Address2,@ApartmentNumber,      
  @City,@CountryID,@StateID,CONCAT(@Zip, @ZipExtension) AS Zip,@Latitude,@Longitude,      
  @Description,@Email,@Favicon,@Phone,@Fax,1,0,@Logo,@ContactPersonFirstName,      
  @ContactPersonLastName,@ContactPersonMiddleName,@ContactPersonPhoneNumber,      
  @RequestType,@OrganizationId,@PlanId,@ClientCount,@Status,      
  @UserId,@CurrentDate,@UserTimeZone;      
       
  --H
  Select @RequestID=RequestId from [dbo].[OrganizationRequest] where OrganizationName=@OrganizationName

     set @oldOrgReq='[]'
     set @newOrgReq=
     (
     select * from [dbo].[OrganizationRequest] WHERE  RequestID=@RequestID
     FOR JSON PATH, INCLUDE_NULL_VALUES  
     );

    Begin Try
     	Exec dbo.usp_adm_SaveAuditLogFromTable 
     	@tablename ='[dbo].[OrganizationRequest]',
     	@Screen =@ScreenName,
     	@oldvalues = @oldOrgReq,
     	@newvalues =@newOrgReq ,
     	@uniquekey ='RequestID',
     	@UserId =@UserId,
     	@IpAddress=@IpAddress;
     End Try
     Begin Catch		
     End Catch;
	
	
    
        
   SELECT 200 AS status , 'Organization Request Details saved successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess ;      
 End      
 else      
  Begin      
    select 403 as status , 'Organization Request Details already exists.' as  [Message],  '' as ErrorDetail, cast(0 as bit) IsSuccess ;      
          
  End      
End      
else if (@action='U')      
Begin      
if not exists (      
 select top 1 RequestID from [dbo].[OrganizationRequest]      
 where OrganizationName=@OrganizationName      
 and Email=@Email and City= @City and RequestID!=@RequestID      
 )      
 Begin      
   select       
    @OldOrganizationName=OrganizationName,      
  @OldAddress1=Address1,      
  @OldAddress2=Address2,      
  @OldApartmentNumber=ApartmentNumber,      
  @OldCity=City,      
  @OldCountryID=CountryID,      
  @OldStateID=StateID,      
  @OldZip=Zip,      
  @OldLatitude=Latitude,      
  @OldLongitude=Longitude,      
  @OldDescription=Description,      
  @OldEmail=Email,      
  @OldFavicon=Favicon,      
  @OldPhone=Phone,      
  @OldFax=Fax,      
  @OldIsActive=IsActive,      
  @OldIsDeleted=IsDeleted,      
  @OldLogo=Logo,      
  @OldContactPersonFirstName=ContactPersonFirstName,      
  @OldContactPersonLastName=ContactPersonLastName,      
  @OldContactPersonMiddleName=ContactPersonMiddleName,      
  @OldContactPersonPhoneNumber=ContactPersonPhoneNumber,      
  @OldRequestType=RequestType,      
  @OldOrganizationId=OrganizationId,      
  @OldPlanId=PlanId,      
  @OldClientCount=ClientCount,   
  @OldUserTimeZone = UserTimeZone,  
  @OldStatus=Status        
     from [dbo].[OrganizationRequest]    where RequestID=@RequestID;       
      
      
   if @Status='Approved'      
    begin      
   SET @guid = NEWID();       
   SET @UserName = [dbo].[udf_EncryptText](@guid, @UserName);              
   SET @Password = [dbo].[udf_EncryptText](@guid, @Password);        
      
   --select * from dbo.Organizations      
      INSERT INTO dbo.Organizations              
            (            
                UserName,Password,isLoginFirstTime , Token, ResetToken, CreatedBy,              
                CreatedOn, CreatedIpAddress, LastModifiedBy, LastModifiedOn,              
                LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy,         
                DeletedOn, DeletedIpAddress, Guid  ,UserTimeZone          
            )            
            VALUES              
            (            
                @UserName, @Password, 1, '', '', @UserId,              
                @CurrentDate, @IpAddress, NULL, NULL, NULL, 1, 0, NULL, NULL, NULL, @guid,@UserTimeZone        
            );       
         
      
   select @OrganizationId=OrganizationId from dbo.Organizations      
   where [Guid]=@guid and UserName=@UserName      
   and CreatedOn=@CurrentDate; 
   
   --H
  
       set @oldOrgvalues='[]'
       set @newOrgvalues=
       (
       select * from [dbo].[organizations] WHERE  OrganizationId=103
       FOR JSON PATH, INCLUDE_NULL_VALUES  
       );

	 Begin Try
       	Exec dbo.usp_adm_SaveAuditLogFromTable 
       	@tablename ='[dbo].[organizations]',
       	@Screen =@ScreenName,
       	@oldvalues = @oldOrgvalues,
       	@newvalues =@newOrgvalues ,
       	@uniquekey ='OrganizationId',
       	@UserId =@UserId,
       	@IpAddress=@IpAddress;
       End Try
       Begin Catch		
       End Catch;
   --
      
          
      
  insert into dbo.OrganizationsDetail      
  (OrganizationId,OrganizationName,OrganizationDetails,Email,      
  MobileNo,[Address],ImagePath,ContactPersonFirstName,ContactPersonMiddleName,      
  ContactPersonLastName,ContactPersonEmail,ContactPersonMobileNo,      
  CountryId,StateId,City,DatabaseDetailId,CreatedBy,CreatedOn,      
  CreatedIpAddress,IsActive,IsDeleted,ContactPersonSuffix,      
  OrganizationTypeId,OrganizationAccountNumber,VIP,ZipCode,ZipExtension,      
  OpeningTime,Businessname)      
  select @OrganizationId,@OrganizationName,'',@Email,@Phone,      
  isnull(@Address1,'')+isnull(@Address2,'') [Address],isnull(@Logo,''),      
  @ContactPersonFirstName,@ContactPersonMiddleName,@ContactPersonLastName,      
  @Email,@Phone,@CountryId,@StateId,@City,      
  @DatabaseDetailId,@UserId,@CurrentDate,@IpAddress,1,0,'',1,'',      
  '',@Zip,@ZipExtension,null,@Businessname;      
      
  --H
     set @oldOrgDetailsvalues='[]'
      set @newOrgDetailsvalues=
      (
      select * from [dbo].[organizationsdetail] WHERE  OrganizationId=@OrganizationId
      FOR JSON PATH, INCLUDE_NULL_VALUES  
      );

    Begin Try
      	Exec dbo.usp_adm_SaveAuditLogFromTable 
      	@tablename ='[dbo].[organizationsdetail]',
      	@Screen =@ScreenName,
      	@oldvalues = @oldOrgDetailsvalues,
      	@newvalues =@newOrgDetailsvalues ,
      	@uniquekey ='OrganizationsDetailId',
      	@UserId =@UserId,
      	@IpAddress=@IpAddress;
      End Try
      Begin Catch		
      End Catch;				
  --
        
      
    end      
      
   --H
   set @oldOrgReq=
		     (
		     select * from [dbo].[OrganizationRequest]  WHERE  RequestID=@RequestID
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )
   --


    update [dbo].[OrganizationRequest]      
    Set      
  OrganizationName=@OrganizationName,      
  Address1=@Address1,      
  Address2=@Address2,      
  ApartmentNumber=@ApartmentNumber,      
  City=@City,      
  CountryID=@CountryID,      
  StateID=@StateID,      
  Zip=CONCAT(@Zip, @ZipExtension),      
  Latitude=@Latitude,      
  Longitude=@Longitude,      
  Description=@Description,      
  Email=@Email,      
  Favicon=@Favicon,      
  Phone=@Phone,      
  Fax=@Fax,      
  IsActive=@IsActive,      
  IsDeleted=@IsDeleted,      
  Logo=@Logo,      
  ContactPersonFirstName=@ContactPersonFirstName,      
  ContactPersonLastName=@ContactPersonLastName,      
  ContactPersonMiddleName=@ContactPersonMiddleName,      
  ContactPersonPhoneNumber=@ContactPersonPhoneNumber,      
  RequestType=@RequestType,      
  OrganizationId=@OrganizationId,      
  PlanId=@PlanId,      
  ClientCount=@ClientCount,      
  Status=@Status,      
  UpdatedBy=@UserId,      
  UpdatedDate=@CurrentDate  ,  
  UserTimeZone =@UserTimeZone  
    where RequestID=@RequestID;      
      
   --H

   INSERT INTO [dbo].[OrganizationRequestLog] (
    [RequestID], [OrganizationName], [Address1], [Address2], [ApartmentNumber], 
    [City], [CountryID], [StateID], [Zip], [Latitude], [Longitude], [Description], 
    [Email], [Favicon], [Phone], [Fax], [IsActive], [IsDeleted], [Logo], 
    [ContactPersonFirstName], [ContactPersonLastName], [ContactPersonMiddleName], 
    [ContactPersonPhoneNumber], [RequestType], [OrganizationId], [PlanId], 
    [ClientCount], [Status], [UpdatedBy], [UpdatedDate], [CreatedBy], [CreatedDate], 
    [DeletedBy], [DeletedDate], [CreatedOn], [CreatedIpAddress], [DeletedIpAddress], 
    [DeletedOn], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn], 
    [UserTimeZone]
)
SELECT 
    orq.RequestID, orq.OrganizationName, orq.Address1, orq.Address2, orq.ApartmentNumber, 
    orq.City, orq.CountryID, orq.StateID, orq.Zip, orq.Latitude, orq.Longitude, 
    orq.Description, orq.Email, orq.Favicon, orq.Phone, orq.Fax, orq.IsActive, 
    orq.IsDeleted, orq.Logo, orq.ContactPersonFirstName, orq.ContactPersonLastName, 
    orq.ContactPersonMiddleName, orq.ContactPersonPhoneNumber, orq.RequestType, 
    orq.OrganizationId, orq.PlanId, orq.ClientCount, orq.Status, orq.UpdatedBy, 
    orq.UpdatedDate, orq.CreatedBy, orq.CreatedDate, orq.DeletedBy, orq.DeletedDate, 
    orq.CreatedOn, orq.CreatedIpAddress, orq.DeletedIpAddress, orq.DeletedOn, 
    orq.LastModifiedBy, orq.LastModifiedIpAddress, orq.LastModifiedOn, 
    orq.UserTimeZone
FROM 
    dbo.OrganizationRequest orq
WHERE 
    orq.RequestID = @RequestID;


     set @newOrgReq=
     (
     select * from [dbo].[OrganizationRequest] WHERE  RequestID=@RequestID
     FOR JSON PATH, INCLUDE_NULL_VALUES  
     );

    Begin Try
     	Exec dbo.usp_adm_SaveAuditLogFromTable 
     	@tablename ='[dbo].[OrganizationRequest]',
     	@Screen =@ScreenName,
     	@oldvalues = @oldOrgReq,
     	@newvalues =@newOrgReq ,
     	@uniquekey ='RequestID',
     	@UserId =@UserId,
     	@IpAddress=@IpAddress;
     End Try
     Begin Catch		
     End Catch;
   --
      
  SELECT 200 AS status , 'Organization Request Details updated successfully.' as  [Message],  '' as ErrorDetail, cast(1 as bit) IsSuccess,@OrganizationId As OrganizationId ;      
       
 End      
 else      
 Begin      
    select 403 as status , 'Organization Request Details already exists.' as  [Message],  '' as ErrorDetail , cast(0 as bit) IsSuccess      
 End      
      
      
      
End      
else if (@action='D')      
Begin      
       select       
  @OldIsActive=IsActive,      
  @OldIsDeleted=IsDeleted      
     from [dbo].[OrganizationRequest]    where RequestID=@RequestID;       
  
  set @oldOrgReq=
		     (
		     select * from [dbo].[OrganizationRequest]  WHERE  RequestID=@RequestID
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )

 update [dbo].[OrganizationRequest]      
    Set      
     UpdatedBy=@UserId,      
  UpdatedDate=@currentdate,      
  IsActive=0,      
  IsDeleted=1,      
  DeletedBy=@UserId,      
  DeletedDate=@currentdate       
    where RequestID=@RequestID;      
   --H   
    set @newOrgReq=
     (
     select * from [dbo].[OrganizationRequest] WHERE  RequestID=@RequestID
     FOR JSON PATH, INCLUDE_NULL_VALUES  
     );

    Begin Try
     	Exec dbo.usp_adm_SaveAuditLogFromTable 
     	@tablename ='[dbo].[OrganizationRequest]',
     	@Screen =@ScreenName,
     	@oldvalues = @oldOrgReq,
     	@newvalues =@newOrgReq ,
     	@uniquekey ='RequestID',
     	@UserId =@UserId,
     	@IpAddress=@IpAddress;
     End Try
     Begin Catch		
     End Catch;
	  SELECT 200 AS status,  
               'Organization Request deleted successfully.' AS [Message],  
               ''                                           AS errordetail;  
End 
 else      
 Begin      
    select 403 as status , 'Organization Request Details not found.' as  [Message],  '' as ErrorDetail , cast(0 as bit) IsSuccess      
 End   

COMMIT TRANSACTION      
END      
END TRY      
BEGIN CATCH      
 IF @@TRANCOUNT > 0      
   ROLLBACK TRANSACTION      
      
  --set @success=0      
   SELECT 500 AS STATUS      
   , 'Something went wrong. Request cannot be processed.' AS [Message]      
   , ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess      
   -- return @success      
END CATCH      
End