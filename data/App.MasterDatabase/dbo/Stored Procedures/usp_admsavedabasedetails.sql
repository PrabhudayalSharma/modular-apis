

CREATE      PROCEDURE [dbo].[usp_admsavedabasedetails]   
    @UserId INT,    
    @DatabaseDetailId INT = 0,    
    @ServerName NVARCHAR(100),    
    @DatabaseName NVARCHAR(100),    
    @UserName NVARCHAR(100),    
    @Password NVARCHAR(100),    
    @ConnectionString NVARCHAR(MAX),    
    @IsCentralised BIT,    
    @IpAddress NVARCHAR(MAX) = NULL,    
    @IsActive BIT,    
    @IsDeleted BIT,    
    @action VARCHAR(1) = 'A',   
	@VersionId INT = 0--sakshi
AS    
BEGIN    
    SET NOCOUNT ON;    
        
    DECLARE @current_date DATETIME2 = GETUTCDATE();    
    DECLARE @guid UNIQUEIDENTIFIER = NEWID();    
    DECLARE @oldServerName NVARCHAR(100),    
            @oldDatabaseName NVARCHAR(100),    
            @oldUserName NVARCHAR(100),    
            @oldPassword NVARCHAR(100),    
            @oldConnectionString NVARCHAR(MAX),    
            @oldIsCentralised BIT,    
            @oldIsActive BIT,    
            @oldIsDeleted BIT;
			
   DECLARE @oldvalues NVARCHAR(MAX) ='',
           @newvalues NVARCHAR(MAX) ='';
    
    IF (@action = 'A')    
    BEGIN    
         
        IF NOT EXISTS (    
            SELECT TOP 1 1    
            FROM dbo.OrganizationDatabaseDetail    
            WHERE DatabaseName = @DatabaseName OR [dbo].[udf_DecryptText](guid,UserName) =  @UserName    
        )    
        BEGIN    
                
            SET @UserName = [dbo].[udf_EncryptText](@guid, @UserName);    
            SET @Password = [dbo].[udf_EncryptText](@guid, @Password);    
                
               
            INSERT INTO dbo.OrganizationDatabaseDetail    
            (    
                ServerName, DatabaseName, UserName, Password,    
                ConnectionString, IsCentralised, CreatedBy, CreatedOn,    
                CreatedIpAddress, LastModifiedBy, LastModifiedOn,    
                LastModifiedIpAddress, IsActive, IsDeleted, DeletedBy,    
                DeletedOn, DeletedIpAddress, [Guid],VersionId   --sakshi 
            )    
            VALUES (    
                @ServerName, @DatabaseName, @UserName, @Password,    
                @ConnectionString, @IsCentralised, @UserId, @current_date,    
                @IpAddress, NULL, NULL, NULL, 1, 0, NULL, NULL, NULL, @guid ,@VersionId + 1    --sakshi
            );   
			
			   set @DatabaseDetailId=scope_identity();
			

			    set @oldvalues='[]'
		        set @newvalues=
		        (
		        select * from [dbo].[OrganizationDatabaseDetail] WHERE  DatabaseDetailId=@DatabaseDetailId
		        FOR JSON PATH, INCLUDE_NULL_VALUES  
		        );

				 Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable 
		        	@tablename ='[dbo].[OrganizationDatabaseDetail]',
		        	@Screen ='Database',
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='DatabaseDetailId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try
		        Begin Catch		
		        End Catch;
                
            SELECT 200 AS Status, 'Database Details saved successfully.' AS [Message], '' AS ErrorDetail;    
        END    
        ELSE    
        BEGIN    
            SELECT 403 AS Status, 'Database Name or UserName already exists.' AS [Message], '' AS ErrorDetail;    
        END    
    END    
    ELSE IF (@action = 'U')    
    BEGIN   

        IF NOT EXISTS (    
            SELECT TOP 1 1    
            FROM dbo.OrganizationDatabaseDetail    
            WHERE (DatabaseName = @DatabaseName OR [dbo].[udf_DecryptText](guid,UserName) =  @UserName )   
              AND DatabaseDetailId != @DatabaseDetailId    
        )    
        BEGIN    
             
            SELECT @guid = [Guid],    
                   @oldServerName = ServerName,    
                   @oldDatabaseName = DatabaseName,    
                   @oldUserName = UserName,    
                   @oldPassword = Password,    
                   @oldConnectionString = ConnectionString,    
                   @oldIsCentralised = IsCentralised,    
                   @oldIsActive = IsActive,    
                   @oldIsDeleted = IsDeleted    
            FROM dbo.OrganizationDatabaseDetail    
            WHERE DatabaseDetailId = @DatabaseDetailId;    
    
            SET @UserName = CASE     
                                WHEN [dbo].[udf_decryptText](@guid, @oldUserName) = @UserName     
                                THEN @oldUserName     
                                ELSE [dbo].[udf_EncryptText](@guid, @UserName)     
         END;    
            SET @Password = CASE     
                                WHEN [dbo].[udf_decryptText](@guid, @oldPassword) = @Password     
                                THEN @oldPassword     
                                ELSE [dbo].[udf_EncryptText](@guid, @Password)     
                            END;    
    
               set @oldvalues=
		        (
		        select * from [dbo].[OrganizationDatabaseDetail] WHERE  DatabaseDetailId=@DatabaseDetailId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )

            UPDATE dbo.OrganizationDatabaseDetail    
            SET ServerName = @ServerName,    
                DatabaseName = @DatabaseName,    
                UserName = @UserName,    
                Password = @Password,    
                ConnectionString = @ConnectionString,    
                IsCentralised = @IsCentralised,    
                LastModifiedBy = @UserId,    
                LastModifiedOn = @current_date,    
                LastModifiedIpAddress = @IpAddress,    
                IsActive = @IsActive,    
                IsDeleted = 0,
				VersionId=VersionId + 1 
            WHERE DatabaseDetailId = @DatabaseDetailId;
			
		
			--Maintain Logs
                  INSERT INTO [dbo].[OrganizationDatabaseDetailLog]    
                  (      
                      [DatabaseDetailId], [ServerName], [DatabaseName], [UserName], [Password], 
                      [ConnectionString], [IsCentralised], 
			      	[CreatedBy], [CreatedOn], [CreatedIpAddress], [LastModifiedBy], [LastModifiedOn], [LastModifiedIpAddress], 
                      [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], [DeletedIpAddress],[VersionId], [Guid]
                  )      
                  SELECT      
                      ci.[DatabaseDetailId], ci.[ServerName], ci.[DatabaseName], ci.[UserName], ci.[Password], 
                      ci.[ConnectionString], ci.[IsCentralised],
			      	ci.[CreatedBy], ci.[CreatedOn], ci.[CreatedIpAddress], ci.[LastModifiedBy], ci.[LastModifiedOn], ci.[LastModifiedIpAddress], 
                      ci.[IsActive], ci.[IsDeleted], ci.[DeletedBy], ci.[DeletedOn], ci.[DeletedIpAddress],ci.[VersionId] - 1, ci.[Guid]       
                  FROM          
                      [dbo].[OrganizationDatabaseDetail] ci     
                  WHERE 
                     ci.[DatabaseDetailId] = @DatabaseDetailId; 

					 
			   set @newvalues=
		        (
		        select * from [dbo].[OrganizationDatabaseDetail] WHERE  DatabaseDetailId=@DatabaseDetailId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
				Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[dbo].[OrganizationDatabaseDetail]',
		        	@Screen ='Database',
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='DatabaseDetailId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try
		        Begin Catch		
		        End Catch;	

    
            SELECT 200 AS Status, 'Database Details updated successfully.' AS [Message], '' AS ErrorDetail;    
        END    
        ELSE    
        BEGIN    
            SELECT 403 AS Status, 'Database Name or UserName already exists.' AS [Message], '' AS ErrorDetail;    
        END    
    END    
    ELSE IF (@action = 'D')    
    BEGIN    
	
	set @oldvalues=
		        (
		        select * from [dbo].[OrganizationDatabaseDetail] WHERE  DatabaseDetailId=@DatabaseDetailId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
        IF EXISTS (    
            SELECT TOP 1 1    
            FROM dbo.OrganizationDatabaseDetail    
            WHERE DatabaseDetailId = @DatabaseDetailId    
        )    
        BEGIN    
            -- Soft delete the record    
            UPDATE dbo.OrganizationDatabaseDetail    
            SET IsActive = 0,    
                IsDeleted = 1,    
                DeletedBy = @UserId,    
                DeletedOn = @current_date,    
                DeletedIpAddress = @IpAddress ,
				VersionId=VersionId + 1 --sakshi
            WHERE DatabaseDetailId = @DatabaseDetailId;    
			
			--Maintain Logs
                  INSERT INTO [dbo].[OrganizationDatabaseDetailLog]    
                  (      
                      [DatabaseDetailId], [ServerName], [DatabaseName], [UserName], [Password], 
                      [ConnectionString], [IsCentralised], 
			      	[CreatedBy], [CreatedOn], [CreatedIpAddress], [LastModifiedBy], [LastModifiedOn], [LastModifiedIpAddress], 
                      [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], [DeletedIpAddress],[VersionId], [Guid]
                  )      
                  SELECT      
                      ci.[DatabaseDetailId], ci.[ServerName], ci.[DatabaseName], ci.[UserName], ci.[Password], 
                      ci.[ConnectionString], ci.[IsCentralised],
			      	ci.[CreatedBy], ci.[CreatedOn], ci.[CreatedIpAddress], ci.[LastModifiedBy], ci.[LastModifiedOn], ci.[LastModifiedIpAddress], 
                      ci.[IsActive], ci.[IsDeleted], ci.[DeletedBy], ci.[DeletedOn], ci.[DeletedIpAddress],ci.[VersionId] - 1, ci.[Guid]       
                  FROM          
                      [dbo].[OrganizationDatabaseDetail] ci     
                  WHERE 
                     ci.[DatabaseDetailId] = @DatabaseDetailId; 

					 
				set @newvalues=
		        (
		        select * from [dbo].[OrganizationDatabaseDetail] WHERE  DatabaseDetailId=@DatabaseDetailId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
				Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[dbo].[OrganizationDatabaseDetail]',
		        	@Screen ='Database',
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='DatabaseDetailId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try
		        Begin Catch		
		        End Catch;	
    
            SELECT 200 AS Status, 'Database Details deleted successfully.' AS [Message], '' AS ErrorDetail;    
        END    
        ELSE    
        BEGIN    
            SELECT 403 AS Status, 'Database Details do not exist.' AS [Message], '' AS ErrorDetail;    
        END    
    END    
END;