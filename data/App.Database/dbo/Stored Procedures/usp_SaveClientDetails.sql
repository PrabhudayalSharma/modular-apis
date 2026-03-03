CREATE   PROCEDURE [dbo].[usp_SaveClientDetails]
    @UserId int, 
    @ClientId INT,
    @OrganizationId INT,
    @ImageUrl NVARCHAR(MAX),
    @MRN NVARCHAR(100),
    @PreferredName NVARCHAR(100),
    @FormerNames NVARCHAR(100),
    @DOB NVARCHAR(50),
    @LastName NVARCHAR(100),
    @FirstName NVARCHAR(100),
    @MiddleInitail NVARCHAR(10),
    @Suffix INT = NULL,
    @GenderAssignedId INT = NULL,
    @GenderExpressionId INT = NULL,
    @SSN NVARCHAR(50),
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
    @FinancialSignatureData NVARCHAR(MAX),
    @Notes NVARCHAR(MAX) = NULL,
    @SelfPay BIT = 0,
    @Username NVARCHAR(100),
	@VersionId int,

	@IsActive BIT,      
    @IsDeleted BIT,    
	@IpAddress nvarchar(max)=null,       
    @action varchar(1)='A' 
AS
BEGIN

set nocount on  
DECLARE @currentDate datetime2=getutcdate();  
DECLARE @guid uniqueidentifier ; 

IF (@action='A')  
  BEGIN
       SET @guid = NEWID();    
    
        IF NOT EXISTS (      
            SELECT TOP 1 UserName     
            FROM org.OrgClientInfo      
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
			
    
            -- Insert into OrgClientInfo table                 			
			INSERT INTO org.OrgClientInfo
            (
                OrganizationId, ImageUrl, MRN, PreferredName, FormerNames, DOB, LastName, FirstName, MiddleInitail,
                Suffix, GenderAssignedId, GenderExpressionId, SSN, MaritalStatusId, RaceId, EthinicityId, IsSignatureOnFile, 
                IsNoticesOnFile, HasPortalAccess, IsLock, PronounsId, EmailId, Password, FinancialSignatureData, Notes, 
                SelfPay, Username, VersionId,CreatedBy,      
                CreatedOn, CreatedIpAddress, LastModifiedBy, LastModifiedOn,      
                LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy,      
                DeletedOn, DeletedIpAddress, Guid    
            )
            VALUES
            (
                @OrganizationId, @ImageUrl, @MRN, @PreferredName, @FormerNames, @DOB, @LastName, @FirstName, @MiddleInitail,
                @Suffix, @GenderAssignedId, @GenderExpressionId, @SSN, @MaritalStatusId, @RaceId, @EthinicityId, @IsSignatureOnFile, 
                @IsNoticesOnFile, @HasPortalAccess, @IsLock, @PronounsId, @EmailId, @Password, @FinancialSignatureData, @Notes, 
                @SelfPay, @Username, @VersionId,@UserId,
				@currentDate,@IpAddress,null,null,
				null,1,0,null,
				null,null,@guid
            );

            SELECT 200 AS Status, 'Client Details saved successfully.' AS [Message], '' AS ErrorDetail; 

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
            FROM org.OrgClientInfo      
            WHERE ([dbo].[udf_DecryptText](Guid, UserName) = @UserName)                 
                  AND IsDeleted = 0 AND ClientId != @ClientId               
        )    
        BEGIN
		        SELECT @guid = [Guid]                          
                 FROM org.OrgClientInfo      
                 WHERE ClientId = @ClientId        
                   
                 SET @UserName = [dbo].[udf_EncryptText](@guid, @Username);      
                 SET @Password = [dbo].[udf_EncryptText](@guid, @Password); 
			     
			     SET @FirstName = [dbo].[udf_EncryptText](@guid, @FirstName); 
			     SET @MiddleInitail = [dbo].[udf_EncryptText](@guid, @MiddleInitail); 
			     SET @LastName = [dbo].[udf_EncryptText](@guid, @LastName); 
			     SET @MRN = [dbo].[udf_EncryptText](@guid, @MRN); 
			     SET @SSN = [dbo].[udf_EncryptText](@guid, @SSN); 
			     SET @PreferredName = [dbo].[udf_EncryptText](@guid, @PreferredName); 
			     SET @DOB = [dbo].[udf_EncryptText](@guid, @DOB);                                       

				 UPDATE org.OrgClientInfo     
                  SET
                      OrganizationId = @OrganizationId,
                      ImageUrl = @ImageUrl,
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
                      FinancialSignatureData = @FinancialSignatureData,
                      Notes = @Notes,
                      SelfPay = @SelfPay,
                      Username = @Username,
                      VersionId = @VersionId,
                      
					  LastModifiedBy = @UserId,      
                      LastModifiedOn = @currentDate,      
                      LastModifiedIpAddress = @IpAddress,      
                      IsActive = @IsActive,      
                      IsDeleted = 0      
                  WHERE 
                      ClientId = @ClientId;

				 
                 SELECT 200 AS Status, 'Client Details updated successfully.' AS [Message], '' AS ErrorDetail;  		     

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
            FROM org.OrgClientInfo      
            WHERE                 
                 ClientId = @ClientId    
        )    
        BEGIN  

		UPDATE org.OrgClientInfo         
            SET      
                LastModifiedBy = @UserId,      
                LastModifiedOn = @currentDate,      
                LastModifiedIpAddress = @IpAddress,      
                IsActive = 0,      
                IsDeleted = 1,      
                DeletedBy = @UserId,      
                DeletedOn = @currentDate,      
                DeletedIpAddress = @IpAddress      
            WHERE ClientId = @ClientId          
      
            SELECT 200 AS Status, 'Client Details deleted successfully.' AS [Message], '' AS ErrorDetail;   

		END

		ELSE
		BEGIN
		 SELECT 403 AS Status, 'Client Details not found.' AS [Message], '' AS ErrorDetail; 
		END
  END

END