create    procedure dbo.usp_adm_SaveClientRequest
@ClientRequestId int =0,
@FirstName NVARCHAR(100),
@MiddleName NVARCHAR(2),
@LastName NVARCHAR(100),
@PreferredName NVARCHAR(210),
@Suffix NVARCHAR(50),
@GenderId int,
@DateOfBirth varchar(20),
@ssn NVARCHAR(50),
@CountryName NVARCHAR(255),
@StreetAddress NVARCHAR(400),
@City NVARCHAR(100),
@State NVARCHAR(100),
@CountryId INT,
@StateId INT,
@Zip NVARCHAR(20),
@MobileNo NVARCHAR(28),
@Reason NVARCHAR(255),
@PersonalEmail NVARCHAR(200),
@InsuranceCompany NVARCHAR(400),
@InsuranceID NVARCHAR(200),
@GroupNumber NVARCHAR(200),
@PolicyholderFName NVARCHAR(400),
@PolicyholderLName NVARCHAR(455),
@PhDateOfBirth varchar(20),	
@OrganizationId [int] ,
@IpAddress NVARCHAR(200)='',
@status varchar(10)='inporcess',
@UserId int=1
as
begin
set nocount on          
DECLARE @currentdate datetime2=getutcdate();          
DECLARE @guid uniqueidentifier ;
BEGIN TRY
BEGIN TRANSACTION;
select @StateID= StateId from mst.MasterState where StateName= @State
and isnull(@StateID,0)=0;
select @CountryID= CountryID from mst.MasterCountries where CountryName= @CountryName
and isnull(@CountryID,0)=0;

if(@ClientRequestId=0)
begin

	 if exists (select top 1 * from [pat].ClientRequest
	 where [dbo].[udf_decryptText](guid, PersonalEmail)= @PersonalEmail and OrganizationId=@OrganizationId
	 and isdeleted=0 
	 )
	 Begin
	  SELECT cast(0 as bit) IsSuccess, 'Your Request already exists.' AS [Message], '' AS ErrorDetail,0 As Data;           
	  rollback transaction
	  return
	 end

	 SET @guid = NEWID(); 


   insert into [pat].ClientRequest
   (FirstName,MiddleName,LastName,PreferredName,Suffix,GenderId,
	DateOfBirth,SSN,CountryName,StreetAddress,City,State,CountryId,StateId,Zip,
	MobileNo,Reason,PersonalEmail,InsuranceCompany,InsuranceID,GroupNumber,
	PolicyholderFName,PolicyholderLName,PhDateOfBirth,Status,
	OrganizationId,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,Guid
	)
	select  [dbo].[udf_EncryptText](@guid, @FirstName),[dbo].[udf_EncryptText](@guid, @MiddleName),
	[dbo].[udf_EncryptText](@guid, @LastName), [dbo].[udf_EncryptText](@guid, @PreferredName),@Suffix,
	@GenderId,	[dbo].[udf_EncryptText](@guid, @DateOfBirth),[dbo].[udf_EncryptText](@guid, @ssn),
	[dbo].[udf_EncryptText](@guid, @CountryName),[dbo].[udf_EncryptText](@guid, @StreetAddress),
	[dbo].[udf_EncryptText](@guid, @City),[dbo].[udf_EncryptText](@guid, @State),
	@CountryId,@StateId,[dbo].[udf_EncryptText](@guid, @Zip),
	[dbo].[udf_EncryptText](@guid, @MobileNo),@Reason,[dbo].[udf_EncryptText](@guid, @PersonalEmail),
	[dbo].[udf_EncryptText](@guid, @InsuranceCompany),[dbo].[udf_EncryptText](@guid, @InsuranceID), [dbo].[udf_EncryptText](@guid, @GroupNumber),
	[dbo].[udf_EncryptText](@guid, @PolicyholderFName),[dbo].[udf_EncryptText](@guid, @PolicyholderLName),
	[dbo].[udf_EncryptText](@guid,@PhDateOfBirth),'InProgress',
	@OrganizationId,@UserId,@currentdate,@IpAddress,1,0,@Guid;

	 SELECT cast(1 as bit) IsSuccess, 'Your Request saved successfully.' AS [Message], '' AS ErrorDetail,scope_identity() As Data;           
      
	-- select 1/0
End
else
Begin

    if exists (select top 1 * from  pat.ClientInfo   
	 where [dbo].[udf_decryptText](guid, EmailId)= @PersonalEmail and OrganizationId=@OrganizationId
	 and isdeleted=0 
	 )
	 Begin
	  SELECT cast(0 as bit) IsSuccess, 'Client already exists.' AS [Message], '' AS ErrorDetail,0 As Data;           
	  rollback transaction
	  return
	 end
	  
	if @status='Declined'
	begin
	    update [pat].ClientRequest set status='Declined' where ClientRequestId=@ClientRequestId;
	End
	else
	Begin
	

	     INSERT INTO pat.ClientInfo         
            (          
                OrganizationId, ImageUrl, MRN, PreferredName, FormerNames, 
				DOB, LastName, FirstName, MiddleInitail,          
                Suffix, GenderAssignedId, GenderExpressionId, SSN, 
				MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile,           
                IsNoticesOnFile, HasPortalAccess, IsLock, PronounsId, 
				EmailId, Password, FinancialSignatureData, Notes,           
                SelfPay, Username, VersionId,CreatedBy,                
                CreatedOn, CreatedIpAddress, IsActive, IsDeleted ,Guid              
            )          
           select  OrganizationId,'','',PreferredName,PreferredName,
		   DateOfBirth,LastName,FirstName,MiddleName,
		   Suffix,GenderId,null,ssn,		   
            null,null,null,0,
			0,0,0,null,
			PersonalEmail,'','',null,
			0,PersonalEmail,1,@userid,@currentdate,@ipaddress,1,0,			
			Guid from [pat].ClientRequest  where ClientRequestId=@ClientRequestId;

			declare @clientid int;
			set  @clientid=scope_identity();

			update [pat].ClientRequest set clientid= @clientid   where ClientRequestId=@ClientRequestId;

			--clm.InsuranceCompanies	--information should be confirm from provider and client 	

			update [pat].ClientRequest set status='Approved' where ClientRequestId=@ClientRequestId;

			insert into pat.ClientInsuranceAndSubscriberInfo
			(ClientId,InsuranceCompanyName,InsuranceCompanyAddress,InsuranceGroupName,
            InsurancePlanName,InsuranceIdNumber,PrimaryInsuranceNotes,
			InsuranceFrontImageUrl,InsuranceBackImageUrl,CreatedBy,
			CreatedOn,CreatedIpAddress,IsActive,IsDeleted,
			InsuranceID,InsuranceTypeId,Coinsurance,Copay,
			Deductible,InsuranceCompanyId,VersionId,Guid
			)
			select @clientid,InsuranceCompany,'',GroupNumber,
			'',InsuranceID,'',
			'','',@userid,
			@currentdate,@IpAddress,1,0,
			InsuranceID,1,'','',
			0,0,1,Guid 
			from [pat].ClientRequest  where ClientRequestId=@ClientRequestId;	


			insert into pat.clientContactinfo
			(ClientId,Phone,PrimaryEmail,SecondaryEmail,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,VersionId,guid)
			select @clientid,MobileNo,PersonalEmail,'',@userid,@currentdate,@IpAddress,1,0  ,1,guid from  [pat].ClientRequest
			where ClientRequestId=@ClientRequestId;

			insert into pat.clientAddressContactInfo
			(ClientId,PrimaryAddress,AptOrUnit,CityName,StateId,
			ZipCode,CreatedBy,CreatedOn,CreatedIpAddress,IsActive,IsDeleted,VersionId,guid)
			select @clientid,@StreetAddress,'',City,StateId,[dbo].[udf_EncryptText](guid, zip) zip,  @userid,@currentdate,@IpAddress,1,0  ,1,guid from  [pat].ClientRequest
			where ClientRequestId=@ClientRequestId;


	End
	SELECT cast(1 as bit) IsSuccess, 'Client request status updated successfully.' AS [Message], '' AS ErrorDetail,@clientid As Data;   
End
  
 COMMIT TRANSACTION;
End Try
	BEGIN CATCH    
       IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION  

	  SELECT  cast(0 as bit) IsSuccess
			, 'Something went wrong. Request cannot be processed.' AS [Message]
			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess
	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
	 source,created_datetime,created_by)
	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
	 ERROR_PROCEDURE(),@CurrentDate,@UserId;

    END CATCH  
END