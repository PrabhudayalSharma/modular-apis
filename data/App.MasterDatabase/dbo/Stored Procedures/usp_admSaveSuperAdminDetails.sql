CREATE   PROCEDURE [dbo].[usp_admSaveSuperAdminDetails]    
    @user_id INT,    
    @SuperAdminLoginId INT = 0,    
    @FirstName NVARCHAR(100),    
    @MiddleName NVARCHAR(100),  
    @LastName NVARCHAR(100),  
    @UserName NVARCHAR(100),   
    @Password NVARCHAR(200),  
    @RoleId INT,    
    @PhoneNumber NVARCHAR(MAX),    
    @Email NVARCHAR(MAX),  
    @IpAddress NVARCHAR(MAX) = NULL,  
    @IsBlock BIT,   
    @IsActive BIT,    
    @IsDeleted BIT,    
    @action VARCHAR(1) = 'A',
	@IsAuditLogsAccess BIT = NULL,
	@IsDatabaseAccess BIT = NULL,
	@IsFaqListAccess BIT = NULL,
	@IsLoginLogsAccess BIT = NULL,
	@IsOrganizationAccess BIT = NULL,
	@IsOrganizationRequestAccess BIT = NULL,
	@IsSupportAccess BIT = NULL,
	@IsUsersAccess BIT = NULL,
	@IsConfigurationsAccess BIT = NULL
AS    
BEGIN    
    DECLARE @current_date DATETIME2 = GETUTCDATE();  
    DECLARE @guid UNIQUEIDENTIFIER;  
 --   DECLARE @oldIsActive BIT;
 --   DECLARE @oldIsDeleted BIT;
 --   DECLARE @oldPassword NVARCHAR(200);
 --   DECLARE @oldUserName NVARCHAR(100);
	--DECLARE @oldSuperAdminLoginId int;
	--DECLARE @oldRoleId int;DECLARE @oldPhoneNumber NVARCHAR(100);
	--DECLARE @oldMiddleName NVARCHAR(100);DECLARE @oldLastName NVARCHAR(100);
	--DECLARE @oldFirstName NVARCHAR(100);DECLARE @oldIsBlock bit;
	--DECLARE @oldEmail NVARCHAR(100);

	set @Email = trim(@Email)
	set @FirstName = trim(@FirstName)
	set @MiddleName = trim(@MiddleName)
	set @LastName = trim(@LastName)

	DECLARE @tablename varchar(200)='SuperAdmin',
		@Screen varchar(200)='SuperAdmin',
		@oldvalues NVARCHAR(MAX) ='',
		@newvalues NVARCHAR(MAX) ='',
		@uniquekey NVARCHAR(200)='SuperAdminLoginId';
  
    -- Encrypt UserName and Password  
    IF (@action = 'A')    
    BEGIN  
        SET @guid = NEWID();  
  
        IF NOT EXISTS (    
            SELECT TOP 1 UserName   
            FROM dbo.SuperAdmin    
            WHERE ( Email = @Email) AND IsDeleted = 0       
        )   
        BEGIN            
            SET @UserName =  @email; --[dbo].[udf_EncryptText](@guid, @UserName);    
            SET @Password = [dbo].[udf_EncryptText](@guid, @Password);  
  
            -- Insert into SuperAdmin table  
            INSERT INTO dbo.SuperAdmin    
            (  
                FirstName, MiddleName, LastName, UserName,    
                Password, RoleId, PhoneNumber, IsBlock, BlockDateTime, CreatedBy,    
                CreatedOn, CreatedIpAddress, LastModifiedBy, LastModifiedOn,    
                LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy,    
                DeletedOn, DeletedIpAddress, Email, Guid,
				[IsAuditLogsAccess], [IsDatabaseAccess], [IsFaqListAccess], [IsLoginLogsAccess],
				[IsOrganizationAccess], [IsOrganizationRequestAccess], [IsSupportAccess], [IsUsersAccess],
				[IsConfigurationsAccess]
            )  
            VALUES    
            (  
                @FirstName, @MiddleName, @LastName, @Email,    
                @Password, @RoleId, @PhoneNumber, @IsBlock, NULL, @user_id,    
                @current_date, @IpAddress, NULL, NULL, NULL, 1, 0, NULL, NULL, NULL, @Email, @guid,
				@IsAuditLogsAccess, @IsDatabaseAccess, @IsFaqListAccess, @IsLoginLogsAccess,
				@IsOrganizationAccess, @IsOrganizationRequestAccess, @IsSupportAccess, @IsUsersAccess,
				@IsConfigurationsAccess
            );   
			
			SET @SuperAdminLoginId = scope_identity();
            SELECT 200 AS Status, 'SuperAdmin Details saved successfully.' AS [Message], '' AS ErrorDetail;
			
			SET @oldvalues = '[]';
			SET @newvalues =
			(
				SELECT * FROM dbo.SuperAdmin WHERE SuperAdminLoginId = @SuperAdminLoginId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
			);

			BEGIN Try
				Exec dbo.usp_adm_SaveAuditLogFromTable
					@tablename = @tablename,
					@Screen = @Screen,
					@oldvalues = @oldvalues,
					@newvalues = @newvalues ,
					@uniquekey = @uniquekey,
					@UserId = @user_id,
					@IpAddress = @IpAddress;

				--select @tablename,@Screen,@oldvalues,@newvalues,@uniquekey,@user_id,@IpAddress
			END Try
			BEGIN Catch		
			END Catch;
        END  
        ELSE    
        BEGIN    
            SELECT 403 AS Status, 'SuperAdmin Username or Email Details already exist.' AS [Message], '' AS ErrorDetail;    
        END   
    END  
    ELSE IF (@action = 'U')    
    BEGIN 
        IF NOT EXISTS (    
            SELECT TOP 1 UserName   
            FROM dbo.SuperAdmin    
            WHERE   
              (--[dbo].[udf_DecryptText](Guid, UserName) = @UserName               
              --OR 
			  Email = @Email) AND IsDeleted = 0   
              AND SuperAdminLoginId != @SuperAdminLoginId    
        )  
        BEGIN  
            SELECT	@guid = [Guid]
					, @Password = CASE WHEN [dbo].[udf_decryptText](@guid, [Password]) = @Password
						THEN [Password] ELSE [dbo].[udf_EncryptText]([Guid], @Password) END
            FROM	[dbo].[SuperAdmin]
            WHERE	[SuperAdminLoginId] = @SuperAdminLoginId;    
            
            SET @UserName = @email;
			
			SET @oldvalues =
			(
				SELECT * from dbo.SuperAdmin WHERE SuperAdminLoginId = @SuperAdminLoginId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
			);
            
            UPDATE dbo.SuperAdmin    
            SET    
                FirstName = @FirstName,    
                MiddleName = @MiddleName,  
                LastName = @LastName,  
                UserName = @Email,    
                Password = @Password,    
                RoleId = @RoleId,    
                PhoneNumber = @PhoneNumber,  
                Email = @Email,  
                IsBlock = @IsBlock,  
                LastModifiedBy = @user_id,    
                LastModifiedOn = @current_date,    
                LastModifiedIpAddress = @IpAddress,    
                IsActive = @IsActive,    
                IsDeleted = 0,
				[IsAuditLogsAccess] = @IsAuditLogsAccess,
				[IsDatabaseAccess] = @IsDatabaseAccess,
				[IsFaqListAccess] = @IsFaqListAccess,
				[IsLoginLogsAccess] = @IsLoginLogsAccess,
				[IsOrganizationAccess] = @IsOrganizationAccess,
				[IsOrganizationRequestAccess] = @IsOrganizationRequestAccess,
				[IsSupportAccess] = @IsSupportAccess,
				[IsUsersAccess] = @IsUsersAccess,
				[IsConfigurationsAccess] = @IsConfigurationsAccess
            WHERE SuperAdminLoginId = @SuperAdminLoginId;    
            SELECT 200 AS Status, 'SuperAdmin Details updated successfully.' AS [Message], '' AS ErrorDetail;

			SET @newvalues =
			(
				SELECT * from dbo.SuperAdmin WHERE SuperAdminLoginId = @SuperAdminLoginId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
			);

			BEGIN Try
				Exec dbo.usp_adm_SaveAuditLogFromTable
					@tablename = @tablename,
					@Screen = @Screen,
					@oldvalues = @oldvalues,
					@newvalues = @newvalues ,
					@uniquekey = @uniquekey,
					@UserId = @User_Id,
					@IpAddress = @IpAddress;
			END Try
			BEGIN Catch		
			END Catch;  
        END  
        ELSE  
        BEGIN  
            SELECT 403 AS Status, 'SuperAdmin Username or Email Details already exist.' AS [Message], '' AS ErrorDetail;  
        END  
    END  
    ELSE IF (@action = 'D')    
    BEGIN  
        IF EXISTS (    
            SELECT TOP 1 UserName   
            FROM dbo.SuperAdmin    
            WHERE SuperAdminLoginId = @SuperAdminLoginId   
        )  
        BEGIN  
		SET @oldvalues =
		(
			SELECT * from dbo.SuperAdmin WHERE SuperAdminLoginId = @SuperAdminLoginId  	
			FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
            UPDATE dbo.SuperAdmin    
            SET    
                LastModifiedBy = @user_id,    
                LastModifiedOn = @current_date,    
                LastModifiedIpAddress = @IpAddress,    
                IsActive = 0,    
                IsDeleted = 1,    
                DeletedBy = @user_id,    
                DeletedOn = @current_date,    
                DeletedIpAddress = @IpAddress    
            WHERE SuperAdminLoginId = @SuperAdminLoginId;    
    
            SELECT 200 AS Status, 'SuperAdmin Details deleted successfully.' AS [Message], '' AS ErrorDetail;  
			
        SET @newvalues=
		(
			SELECT * from dbo.SuperAdmin WHERE SuperAdminLoginId = @SuperAdminLoginId	
			FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
		
		BEGIN Try
			Exec dbo.usp_adm_SaveAuditLogFromTable
				@tablename = @tablename,
				@Screen = @Screen,
				@oldvalues = @oldvalues,
				@newvalues = @newvalues ,
				@uniquekey = @uniquekey,
				@UserId = @User_Id,
				@IpAddress = @IpAddress;
		END Try
		BEGIN Catch		
		END Catch;  
        END  
        ELSE  
        BEGIN  
            SELECT 403 AS Status, 'SuperAdmin Details not found.' AS [Message], '' AS ErrorDetail;  
        END  
    END  
END;