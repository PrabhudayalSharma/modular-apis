

CREATE     PROCEDURE [dbo].[usp_SaveClientDemographicDetails]        
    @userid int,         
    @ClientId INT,        
    @OrganizationId INT,        
    --@ImageUrl NVARCHAR(MAX),        
    @MRN NVARCHAR(100),        
    @PreferredName NVARCHAR(MAx),        
    @FormerNames NVARCHAR(100),        
    @DOB NVARCHAR(Max),        
    @LastName NVARCHAR(MAX),        
    @FirstName NVARCHAR(MAX),        
    @MiddleInitail NVARCHAR(MAx),        
    @Suffix INT = NULL,        
    @GenderAssignedId INT = NULL,        
    @GenderExpressionId INT = NULL,        
    @SSN NVARCHAR(MAx),        
    @MaritalStatusId INT = NULL,        
    @RaceId INT = NULL,        
    @EthinicityId INT = NULL,        
    @IsSignatureOnFile BIT,        
    @IsNoticesOnFile BIT,        
    @HasPortalAccess BIT,        
    @IsLock BIT = 0,        
    @PronounsId INT = NULL,        
    @EmailId NVARCHAR(100),        
    @Password NVARCHAR(100),        
    --@FinancialSignatureData NVARCHAR(MAX),        
    @Notes NVARCHAR(MAX) = NULL,        
    @SelfPay BIT = 0,        
    @Username NVARCHAR(MAx),        
    @VersionId int,
	@TimeZoneId int,
	@TimeZoneName nvarchar(100) null,
        
    @IsActive BIT,              
    @IsDeleted BIT,            
    @IpAddress nvarchar(max)=null,               
    @action varchar(1)='A' ,
	@ScreenName varchar(200)
         
 --@xml_GuardianDetails XML = '',        
 --@xml_PracticeAssignment XML='',        
 --@xml_ReferralSource XML=''        
         
AS        
BEGIN        
        
set nocount on          
DECLARE @currentdate datetime2=getutcdate();          
DECLARE @guid uniqueidentifier ;         
 
DECLARE @ErrorMessage NVARCHAR(4000);    
DECLARE @ErrorTable NVARCHAR(100);
DECLARE	
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='';


BEGIN TRY

	-- Start the transaction
        BEGIN TRANSACTION;        

IF EXISTS (        
            
      SELECT TOP 1 SSN             
            FROM pat.ClientInfo              
            WHERE ([dbo].[udf_DecryptText](Guid, SSN) =  @SSN)  AND ClientId != @ClientId                                                               
        )         
	BEGIN
		 SELECT 400   Status, 'SSN Already Exist.' AS [Message], '' AS ErrorDetail; 
		 RETURN;
	END
        
IF (@action='A')          
  BEGIN        
       SET @guid = NEWID();            
            
        IF NOT EXISTS (              
            SELECT TOP 1 UserName             
            FROM pat.ClientInfo                 
            WHERE ([dbo].[udf_DecryptText](Guid, UserName) = @UserName)                         
                  AND IsDeleted = 0                 
        )         
  BEGIN        
   
   SET @UserName = [dbo].[udf_EncryptText](@guid, @Username);              
   SET @Password = [dbo].[udf_EncryptText](@guid, @Password);         
           
   SET @FirstName = [dbo].[udf_EncryptText](@guid, @FirstName);         
   SET @MiddleInitail = [dbo].[udf_EncryptText](@guid, @MiddleInitail);         
   SET @LastName = [dbo].[udf_EncryptText](@guid, @LastName);         
   SET @MRN = [dbo].[udf_EncryptText](@guid, @MRN);         
   SET @SSN = [dbo].[udf_EncryptText](@guid, @SSN);         
   SET @PreferredName = [dbo].[udf_EncryptText](@guid, @PreferredName);         
   SET @DOB = [dbo].[udf_EncryptText](@guid, @DOB);         
   Set @EmailId=  [dbo].[udf_EncryptText](@guid, @EmailId);         
            
            -- Insert into OrgClientInfo table                            
   INSERT INTO pat.ClientInfo       
            (        
                OrganizationId, MRN, PreferredName, FormerNames, DOB, LastName, FirstName, MiddleInitail,        
                Suffix, GenderAssignedId, GenderExpressionId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile,         
                IsNoticesOnFile, HasPortalAccess, IsLock, PronounsId, EmailId, Password, Notes,         
                SelfPay, Username, VersionId,CreatedBy,              
                CreatedOn, CreatedIpAddress, LastModifiedBy, LastModifiedOn,              
                LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy,              
                DeletedOn, DeletedIpAddress, Guid  , TimeZoneName,TimeZoneId         
            )        
            VALUES        
            (        
                @OrganizationId, @MRN, @PreferredName, @FormerNames, @DOB, @LastName, @FirstName, @MiddleInitail,        
                @Suffix, @GenderAssignedId, @GenderExpressionId, @SSN, @MaritalStatusId, @RaceId, @EthinicityId, @IsSignatureOnFile,         
                @IsNoticesOnFile, @HasPortalAccess, @IsLock, @PronounsId, @EmailId, @Password, @Notes,         
                @SelfPay, @Username, @VersionId+1,@userid,        
                @currentdate,@IpAddress,null,null,        
                null,1,0,null,        
                null,null,@guid,@TimeZoneName,@TimeZoneId        
            );        
        
		  SELECT TOP 1 @ClientId=ClientId ,
			@FirstName= [dbo].[udf_DecryptText](Guid, FirstName) ,
			@LastName= [dbo].[udf_DecryptText](Guid, LastName) ,
			@Username= [dbo].[udf_DecryptText](Guid, Username) 
            FROM pat.ClientInfo             
            WHERE Username = @Username                        
                  AND IsDeleted = 0    
		 
		    print(@ClientId)
           
           -- Generate MRN using the udf_GenerateClientCode function
           
		    SET @MRN = [dbo].[udf_GenerateClientMRN](@OrganizationId, @ClientId, @FirstName, @LastName);
           
		    print(@MRN)
		
		--Insert into user table

		   if(@ClientId != 0 or @ClientId  !=NUll)
		   BEGIN		
            
           INSERT INTO org.[User] (
                FirstName, LastName, Email, Password, MobileNo, RoleId, UserTimeZone, 
				IsActive, IsDeleted, CreatedBy, CreatedOn, 
                Guid, OrganizationId, CreatedIpAddress
            )
            VALUES (
                @FirstName,@LastName,@Username,@Password,'',4,@TimeZoneName,
				1,0,@userid,@currentdate,
				@guid,@OrganizationId,@IpAddress
            );

			Select @userid=userId from org.[User]
			where Email=@Username	

		   END

		   -- Update the ClientInfo And UserId with the generated MRN
           UPDATE  pat.ClientInfo
           SET MRN =[dbo].[udf_EncryptText](@guid, @MRN) ,UserId=@userid
           WHERE ClientId = @ClientId;

		--Maintain Logs
				set @oldvalues='[]'
		        set @newvalues=
		        (
		        select * from [pat].ClientInfo  WHERE ([dbo].[udf_DecryptText](Guid, UserName) = @UserName)   
		        FOR JSON PATH, INCLUDE_NULL_VALUES  
		        );
 		        
		        Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientInfo]',
		        	@Screen =@ScreenName,
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='ClientId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try 
		        Begin Catch		
		        End Catch;
     
            SELECT 200 AS Status, 'Client Details saved successfully.' AS [Message], '' AS ErrorDetail,@ClientId As ClientId;         
        
  END        
          
  ELSE        
  BEGIN        
   SELECT 403 AS Status, 'Client Username or Email Details already exist.' AS [Message], '' AS ErrorDetail;        
  END        
  END        
        
ELSE IF (@action = 'U')              
  BEGIN        
  IF NOT EXISTS (        
          
      SELECT TOP 1 UserName             
            FROM pat.ClientInfo              
            WHERE ([dbo].[udf_DecryptText](Guid, UserName) =  @UserName)                         
                  AND IsDeleted = 0 AND ClientId != @ClientId                        
        )            
        BEGIN      
		
       set @oldvalues=
		(
		select * from [pat].[ClientInfo] WHERE ClientId=@ClientId    FOR JSON PATH, INCLUDE_NULL_VALUES  
		)

		Declare @User_ID int;
       
       
	    SELECT 
    @guid = [Guid],
    @Password = Password,
    @User_ID = UserId,
    @Username = CASE WHEN [dbo].[udf_DecryptText](Guid, Username) = @Username THEN Username ELSE [dbo].[udf_EncryptText](Guid, @Username) END,
    @MRN = CASE WHEN [dbo].[udf_DecryptText](Guid, MRN) = @MRN THEN MRN ELSE [dbo].[udf_EncryptText](Guid, @MRN) END,
    @FirstName = CASE WHEN [dbo].[udf_DecryptText](Guid, FirstName) = @FirstName THEN FirstName ELSE [dbo].[udf_EncryptText](Guid, @FirstName) END,
    @MiddleInitail = CASE WHEN [dbo].[udf_DecryptText](Guid, MiddleInitail) = @MiddleInitail THEN MiddleInitail ELSE [dbo].[udf_EncryptText](Guid, @MiddleInitail) END,
    @LastName = CASE WHEN [dbo].[udf_DecryptText](Guid, LastName) = @LastName THEN LastName ELSE [dbo].[udf_EncryptText](Guid, @LastName) END,
    @SSN = CASE WHEN [dbo].[udf_DecryptText](Guid, SSN) = @SSN THEN SSN ELSE [dbo].[udf_EncryptText](Guid, @SSN) END,
    @PreferredName = CASE WHEN [dbo].[udf_DecryptText](Guid, PreferredName) = @PreferredName THEN PreferredName ELSE [dbo].[udf_EncryptText](Guid, @PreferredName) END,
    @DOB = CASE WHEN [dbo].[udf_DecryptText](Guid, DOB) = @DOB THEN DOB ELSE [dbo].[udf_EncryptText](Guid, @DOB) END,
    @EmailId = CASE WHEN [dbo].[udf_DecryptText](Guid, EmailId) = @EmailId THEN EmailId ELSE [dbo].[udf_EncryptText](Guid, @EmailId)END
FROM 
    pat.ClientInfo
WHERE 
    ClientId = @ClientId;

		--SET @UserName = [dbo].[udf_EncryptText](@guid, @Username);              
 		

  UPDATE pat.ClientInfo            
                  SET        
                      OrganizationId = @OrganizationId,        
                      --ImageUrl = @ImageUrl,        
                      MRN = @MRN,        
                      PreferredName = @PreferredName,        
                      FormerNames = @FormerNames,        
                      DOB = @DOB,        
                      LastName = @LastName,        
                      FirstName = @FirstName,        
                      MiddleInitail = @MiddleInitail,        
                      Suffix = @Suffix,        
                      GenderAssignedId = @GenderAssignedId,        
                      GenderExpressionId = @GenderExpressionId,        
                      SSN = @SSN,        
                      MaritalStatusId = @MaritalStatusId,        
                      RaceId = @RaceId,        
                      EthinicityId = @EthinicityId,        
                      IsSignatureOnFile = @IsSignatureOnFile,        
                      IsNoticesOnFile = @IsNoticesOnFile,        
                      HasPortalAccess = @HasPortalAccess,        
                      IsLock = @IsLock,        
                      PronounsId = @PronounsId,        
                      EmailId = @EmailId,        
                      Password = @Password,        
                      --FinancialSignatureData = @FinancialSignatureData,        
                      Notes = @Notes,        
                      SelfPay = @SelfPay,        
                      Username = @Username,        
                      VersionId = VersionId+1,        
                      guid=@guid,        
                      LastModifiedBy = @userid,              
                      LastModifiedOn = @currentdate,              
                      LastModifiedIpAddress = @IpAddress,              
                      IsActive = @IsActive,              
                      IsDeleted = 0  ,
					  TimeZoneName=@TimeZoneName,
					  TimeZoneId=@TimeZoneId
                  WHERE         
                      ClientId = @ClientId;        
					  
					--
    --Maintain Logs        
    --Select * from pat.[ClientInfoLog]        
    INSERT INTO pat.[ClientInfoLog]        
    (        
                     ClientId, OrganizationId, MRN, PreferredName, DOB, LastName, FirstName, MiddleInitail, Suffix,         
                     GenderAssignedId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile, IsNoticesOnFile,         
                     HasPortalAccess, FormerNames, PronounsId, EmailId, Password, IsLock,         
                     GenderExpressionId, SelfPay, Notes, Username, VersionId, UserId, CreatedBy, CreatedOn, CreatedIpAddress,         
                     LastModifiedBy, LastModifiedOn, LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy, DeletedOn,         
                     DeletedIpAddress, Guid        
                 )        
                 SELECT         
                     ClientId, OrganizationId, MRN, PreferredName, DOB, LastName, FirstName, MiddleInitail, Suffix,         
                     GenderAssignedId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile, IsNoticesOnFile,         
                     HasPortalAccess, FormerNames, PronounsId, EmailId, Password, IsLock,         
                     GenderExpressionId, SelfPay, Notes, Username, VersionId - 1 AS VersionId ,               
                     UserId,CreatedBy,  CreatedOn, CreatedIpAddress,         
                     LastModifiedBy,   LastModifiedOn,  LastModifiedIpAddress,         
                     IsActive,  IsDeleted,  DeletedBy,  DeletedOn, DeletedIpAddress,Guid        
                             
                 FROM         
                     pat.ClientInfo     
                 WHERE         
                     ClientId = @ClientId;        
        
      ----------------------------------------------------------        
       set @newvalues=
	   (
	   select * from [pat].[ClientInfo] WHERE ClientId=@ClientId    FOR JSON PATH, INCLUDE_NULL_VALUES  
	   )
 
	   Begin Try
	   Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientInfo]',
	   @Screen =@ScreenName,
	   @oldvalues = @oldvalues,
	   @newvalues =@newvalues ,
	   @uniquekey ='ClientId',
	   @UserId =@UserId,
	   @IpAddress=@IpAddress;
	   End Try
	   Begin Catch		
	   End Catch;

	  --update user	
	 
	  SELECT TOP 1 
			@FirstName= [dbo].[udf_DecryptText](Guid, FirstName) ,
			@LastName= [dbo].[udf_DecryptText](Guid, LastName) ,
			@Username= [dbo].[udf_DecryptText](Guid, Username) 
            FROM pat.ClientInfo             
            WHERE ClientId=@ClientId                         
                  AND IsDeleted = 0 
       UPDATE org.[User]
       SET 
           FirstName = @FirstName,
           LastName = @LastName,
           Email = @Username,
           Password = @Password,
           MobileNo = '',  
           RoleId = 4,     
           UserTimeZone = @TimeZoneName,
           IsActive = @IsActive,
           IsDeleted = 0,
           LastModifiedBy = @userid,
           LastModifiedOn = @currentdate,
           Guid = @guid,
           OrganizationId = @OrganizationId,
           LastModifiedIpAddress = @IpAddress
       WHERE 
           UserId = @User_ID;  
    
        
  SELECT 200   Status, 'Client Details updated successfully.' AS [Message], '' AS ErrorDetail,@ClientID As ClientId;         
  END        
          
  ELSE        
  BEGIN        
   SELECT 403 AS Status, 'Client Details not found.' AS [Message], '' AS ErrorDetail;         
  END        
          
        
  END        
        
ELSE IF (@action = 'D')              
  BEGIN            
    IF EXISTS (              
            SELECT TOP 1 UserName             
            FROM pat.ClientInfo           
            WHERE                         
                 ClientId = @ClientId            
        )            
        BEGIN  
		
		 set @oldvalues=
	   (
	   select * from [pat].[ClientInfo] WHERE ClientId=@ClientId    FOR JSON PATH, INCLUDE_NULL_VALUES  
	   )
        
  UPDATE pat.ClientInfo           
            SET              
                LastModifiedBy = @userid,              
                LastModifiedOn = @currentdate,              
                LastModifiedIpAddress = @IpAddress,              
                IsActive = 0,              
                IsDeleted = 1,              
                DeletedBy = @userid,              
                DeletedOn = @currentdate,              
                DeletedIpAddress = @IpAddress              
            WHERE ClientId = @ClientId           
                
        
              
     --Maintain Log        
         INSERT INTO pat.[ClientInfoLog]       
    (        
                     ClientId, OrganizationId, MRN, PreferredName, DOB, LastName, FirstName, MiddleInitail, Suffix,         
                     GenderAssignedId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile, IsNoticesOnFile,         
                     HasPortalAccess, FormerNames, PronounsId, EmailId, Password, IsLock,         
                     GenderExpressionId, SelfPay, Notes, Username, VersionId, UserId, CreatedBy, CreatedOn, CreatedIpAddress,         
                     LastModifiedBy, LastModifiedOn, LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy, DeletedOn,         
                     DeletedIpAddress, Guid        
                 )        
                 SELECT         
                     ClientId, OrganizationId, MRN, PreferredName, DOB, LastName, FirstName, MiddleInitail, Suffix,         
               GenderAssignedId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile, IsNoticesOnFile,         
                     HasPortalAccess, FormerNames, PronounsId, EmailId, Password, IsLock,         
                     GenderExpressionId, SelfPay, Notes, Username, VersionId  ,               
                     UserId,CreatedBy,  CreatedOn, CreatedIpAddress,         
                     LastModifiedBy,   LastModifiedOn,  LastModifiedIpAddress,         
                     IsActive,  IsDeleted,  DeletedBy,  DeletedOn, DeletedIpAddress,Guid        
                             
                 FROM         
                     pat.ClientInfo    
                 WHERE         
                     ClientId = @ClientId;        
           
   -------------------------------------------------------------------------------------        
     set @newvalues=
	   (
	   select * from [pat].[ClientInfo] WHERE ClientId=@ClientId    FOR JSON PATH, INCLUDE_NULL_VALUES  
	   )
 
	   Begin Try
	   Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientInfo]',
	   @Screen =@ScreenName,
	   @oldvalues = @oldvalues,
	   @newvalues =@newvalues ,
	   @uniquekey ='ClientId',
	   @UserId =@UserId,
	   @IpAddress=@IpAddress;
	   End Try
	   Begin Catch		
	   End Catch;      
           
        
            SELECT 200 AS Status, 'Client Details deleted successfully.' AS [Message], '' AS ErrorDetail,@ClientID As ClientId;           
        
  END        
        
  ELSE        
  BEGIN        
   SELECT 403 AS Status, 'Client Details not found.' AS [Message], '' AS ErrorDetail;         
  END        
  END 
 
 COMMIT TRANSACTION;
	End Try
	BEGIN CATCH    
        SET @ErrorMessage = ERROR_MESSAGE();    
        SET @ErrorTable = ERROR_PROCEDURE();    
       
	   ROLLBACK TRANSACTION;  
       
	   SELECT 500 AS Status, CONCAT('An error occurred in the ', @ErrorTable, ' table: ', @ErrorMessage) AS [Message],'' AS ErrorDetail;;    
    END CATCH  
END