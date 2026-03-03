
CREATE    PROCEDURE [dbo].[usp_admSaveOrganization]  
  @UserId           INT,  
  @OrganizationId   INT = 0,  
  @UserName         NVARCHAR(300),  
  @Password         NVARCHAR(200),  
  @isLoginFirstTime BIT,  
  @Token            NVARCHAR(max),  
  @ResetToken       NVARCHAR(max),  
  @IpAddress        NVARCHAR(max) = NULL,  
  @IsActive         BIT,  
  @IsDeleted        BIT,  
  @UserTimeZone     NVARCHAR(3),  
  @action           VARCHAR(1) = 'A' ,  
  --OrganizationDetails  
  @OrganizationName          NVARCHAR (100),  
  @OrganizationDetails       NVARCHAR (200),  
  @Email                     NVARCHAR (250),  
  @MobileNo                  NVARCHAR (20) =NULL,  
  @Address                   NVARCHAR (400) =NULL,  
  @ImagePath                 NVARCHAR (100) =NULL,  
  @ContactPersonFirstName    NVARCHAR (50) =NULL,  
  @ContactPersonMiddleName   NVARCHAR (50) =NULL,  
  @ContactPersonLastName     NVARCHAR (50) =NULL,  
  @ContactPersonEmail        NVARCHAR (50) =NULL,  
  @ContactPersonMobileNo     NVARCHAR (15)= NULL,  
  @CountryID                 INT =NULL,  
  @StateID                   INT = NULL,  
  @City                      NVARCHAR (100) =NULL,  
  @DatabaseDetailId          INT=0,  
  @ContactPersonSuffix       INT,  
  @OrganizationTypeId        INT,  
  @OrganizationAccountNumber NVARCHAR (50) =NULL,  
  @VIP                       BIT,  
  @ZipCode                   INT,  
  @ZipExtension              INT,  
  @OpeningTime               NVARCHAR (50) =NULL,  
  @Businessname              NVARCHAR (50) =NULL,  
  @State                     NVARCHAR (150) =NULL,  
  @CountryName               NVARCHAR (150) =NULL ,
  @ScreenName                NVARCHAR (350) =NULL
AS  
  BEGIN  
    DECLARE @current_date DATETIME2 = Getutcdate();  
    DECLARE @guid UNIQUEIDENTIFIER;  
    DECLARE @oldIsActive                  BIT;  
    DECLARE @oldIsDeleted                 BIT;  
    DECLARE @oldPassword                  NVARCHAR(200);  
    DECLARE @oldUserName                  NVARCHAR(100);  
    DECLARE @oldOrganizationId            INT;  
    DECLARE @oldToken                     NVARCHAR(100);  
    DECLARE @oldResetToken                NVARCHAR(100);  
    DECLARE @oldisLoginFirstTime          NVARCHAR(100);  
    DECLARE @oldUserTimeZone              NVARCHAR(3);  
    DECLARE @oldBusinessname              NVARCHAR(100);  
    DECLARE @oldAddress                   NVARCHAR(100);  
    DECLARE @oldZipExtension              INT=NULL;  
    DECLARE @oldZipCode                   INT =NULL;  
    DECLARE @oldVIP                       BIT;  
    DECLARE @oldStateID                   INT =NULL;  
    DECLARE @oldOrganizationTypeId        INT= NULL;  
    DECLARE @oldOrganizationName          NVARCHAR(100);  
    DECLARE @oldOrganizationDetails       NVARCHAR(100);  
    DECLARE @oldOrganizationAccountNumber NVARCHAR(100);  
    DECLARE @oldOpeningTime               NVARCHAR(100);  
    DECLARE @oldMobileNo                  NVARCHAR(100);  
    DECLARE @oldImagePath                 NVARCHAR(max);  
    DECLARE @oldEmail                     NVARCHAR(200);  
    DECLARE @oldDatabaseDetailId          INT;  
    DECLARE @oldCountryID                 INT =NULL;  
    DECLARE @oldContactPersonSuffix       INT;  
    DECLARE @oldContactPersonMobileNo     NVARCHAR(200);  
    DECLARE @oldContactPersonMiddleName   NVARCHAR(100);  
    DECLARE @oldContactPersonLastName     NVARCHAR(100);  
    DECLARE @oldContactPersonFirstName    NVARCHAR(100);  
    DECLARE @oldContactPersonEmail        NVARCHAR(100);  
    DECLARE @oldCity                      NVARCHAR(100);  
    SELECT @StateID= stateid  
    FROM   dbo.masterstate  
    WHERE  statename= @State  
    AND    Isnull(@StateID,0)=0;  
	      
    SELECT @CountryID= countryid  
    FROM   dbo.mastercountries  
    WHERE  countryname= @CountryName  
    AND    Isnull(@CountryID,0)=0;  
	--H
	DECLARE @oldOrgvalues NVARCHAR(MAX) ='',@oldOrgDetailsvalues NVARCHAR(MAX) ='',
           @newOrgvalues NVARCHAR(MAX) ='',@newOrgDetailsvalues NVARCHAR(MAX) ='';
      
    IF (@action = 'A')  
    BEGIN  
      SET @guid = Newid();  
      IF NOT EXISTS  
      (  
             SELECT TOP 1  
                    username  
             FROM   dbo.organizations O  
             JOIN   dbo.organizationsdetail OD  
             ON     o.organizationid=od.organizationid  
             WHERE  (  
                           [dbo].[Udf_decrypttext](guid, username) = @UserName)  
             AND    o.isdeleted = 0  
             AND    od.organizationname=@OrganizationName )  
      BEGIN  
        SET @UserName = [dbo].[Udf_encrypttext](@guid, @UserName);  
        SET @Password = [dbo].[Udf_encrypttext](@guid, @Password);  
        INSERT INTO dbo.organizations  
                    (  
                     username,  password,  isloginfirsttime ,  token,  resettoken,  createdby,  createdon,  
                     createdipaddress,  lastmodifiedby,  lastmodifiedon,  lastmodifiedipaddress,  
                     isactive,  isdeleted,  deletedby,  deletedon,  deletedipaddress,  
                     guid ,  UserTimeZone  
                    )  
                    VALUES  
                    (  
                      @UserName,  @Password,  @isLoginFirstTime,  @Token,  @ResetToken,  
                      @UserId,  @current_date,  @IpAddress,  NULL,  NULL,  NULL,  
                      1,  0,  NULL,  NULL,  NULL,  
                      @guid , @UserTimeZone  
                    );  
          
        
        
        --Add OrganizationDetails  
        SELECT @OrganizationId=organizationid  
        FROM   dbo.organizations  
        WHERE  [Guid]=@guid  
        AND    username=@UserName  
        AND    createdon=@current_date;  

		--AuditLogs For Organization 
		--H
					set @oldOrgvalues='[]'
					set @newOrgvalues=
					(
					select * from [dbo].[organizations] WHERE  OrganizationId=@OrganizationId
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
		 
        INSERT INTO dbo.organizationsdetail  
                    (  
                      organizationid,  organizationname,  organizationdetails,  email,  
                      mobileno,  [Address],  imagepath,  contactpersonfirstname,  contactpersonmiddlename,  contactpersonlastname,  
                      contactpersonemail,  contactpersonmobileno,  countryid,  stateid,  city,  databasedetailid,  
                      createdby,  createdon,  createdipaddress,  isactive,  isdeleted,  
                      contactpersonsuffix,  organizationtypeid,  organizationaccountnumber,  vip,  
                      zipcode,  zipextension,  openingtime,  businessname  
                    )  
                    VALUES  
                    (  
                      @OrganizationId,  @OrganizationName,  @OrganizationDetails,  @Email,  
					  @MobileNo,  @Address,  Isnull(@ImagePath,''),  @ContactPersonFirstName,  @ContactPersonMiddleName,  
                      @ContactPersonLastName,  @ContactPersonEmail,  @ContactPersonMobileNo,  
                      @CountryId,  @StateId,  @City,  @DatabaseDetailId,  @UserId,  @current_date,  
                      @IpAddress,  1,0,Isnull(@ContactPersonSuffix,''),  @OrganizationTypeId,  
                      Isnull(@OrganizationAccountNumber,'') ,  Isnull(@VIP,''),  
                      @ZipCode,  Isnull(@ZipExtension,0),  Isnull(@OpeningTime,0),  @Businessname  
                    );  
          
        --AuditLogs For OrganizationDetails  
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


        SELECT 200                                        AS status,  
               'Organization Details saved successfully.' AS [Message],  
               ''                                         AS errordetail;  
        
      END  
      ELSE  
      BEGIN  
        SELECT 403                                   AS status,  
               'Organization Details already exist.' AS [Message],  
               ''                                    AS errordetail;  
        
      END  
    END  
    ELSE  
    IF (@action = 'U')  
    BEGIN  
      IF NOT EXISTS  
      (  
             SELECT TOP 1  
                    username  
             FROM   dbo.organizations O  
             JOIN   dbo.organizationsdetail OD  
             ON     o.organizationid=od.organizationid  
             WHERE  (  
                           [dbo].[Udf_decrypttext](guid, o.username) = @UserName)  
             AND    o.isdeleted = 0  
             AND    od.organizationname=@OrganizationName  
             AND    o.organizationid != @OrganizationId )  
      BEGIN  
        SELECT @guid = [Guid],  
               @oldIsActive =  isactive,  
               @oldIsDeleted = isdeleted,  
               @oldPassword =  password,  
               @oldUserName =  username  
        FROM   dbo.organizations  
        WHERE  organizationid = @OrganizationId 
		--H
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

        --SET @UserName = [dbo].[Udf_encrypttext](@guid, @UserName);  
        --SET @Password = [dbo].[Udf_encrypttext](@guid, @Password);  
       
	   
       set @oldOrgvalues=
		     (
		     select * from [dbo].[organizations]  WHERE  OrganizationId=@OrganizationId
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )
	   UPDATE dbo.organizations  
        SET    username = @UserName,  
               password = @Password,  
               isloginfirsttime = @isLoginFirstTime,  
               usertimezone =@UserTimeZone,  
               token = @Token,  
               resettoken = @ResetToken,  
               lastmodifiedby = @UserId,  
               lastmodifiedon = @current_date,  
               lastmodifiedipaddress = @IpAddress,  
               isactive = @IsActive,  
               isdeleted = 0  
        WHERE  organizationid = @OrganizationId ;  
          
        --AuditLogs For Organization  
        --H
		--Insert Organization into log table
		INSERT INTO [dbo].[OrganizationsLog] (
         [OrganizationId], [UserName], [Password], [isLoginFirstTime], [Token], 
         [ResetToken], [CreatedBy], [CreatedOn], [CreatedIpAddress], 
         [LastModifiedBy], [LastModifiedOn], [LastModifiedIpAddress], 
         [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], 
         [DeletedIpAddress], [Guid], [UserTimeZone]
        )
        SELECT 
            ci.OrganizationId, ci.UserName, ci.Password, ci.isLoginFirstTime, ci.Token, 
			ci.ResetToken, ci.CreatedBy, ci.CreatedOn, ci.CreatedIpAddress, ci.LastModifiedBy, 
            ci.LastModifiedOn, ci.LastModifiedIpAddress, ci.IsActive, ci.IsDeleted, 
            ci.DeletedBy, ci.DeletedOn, ci.DeletedIpAddress, 
            ci.Guid, ci.UserTimeZone
        FROM 
            dbo.organizations ci
        WHERE 
            ci.OrganizationId = @OrganizationId;

        set @newOrgvalues=
		        (
		        select * from [dbo].[organizations] WHERE  OrganizationId=@OrganizationId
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
        set @oldOrgDetailsvalues=
		     (
		     select * from [dbo].[organizationsdetail] WHERE  OrganizationId=@OrganizationId
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )
    

        UPDATE dbo.organizationsdetail  
        SET    organizationname=@OrganizationName,  
               organizationdetails=Isnull(@OrganizationDetails,''),  
               email=@Email,  
               mobileno=@MobileNo,  
               address=@Address,  
               imagepath=@ImagePath,  
               contactpersonfirstname=@ContactPersonFirstName,  
               contactpersonmiddlename=@ContactPersonMiddleName,  
               contactpersonlastname=@ContactPersonLastName,  
               contactpersonemail=@ContactPersonEmail,  
               contactpersonmobileno=@ContactPersonMobileNo,  
               countryid=@CountryId,  
               stateid=@StateId,  
               city=@City,  
               databasedetailid=@DatabaseDetailId,  
               contactpersonsuffix=Isnull(@ContactPersonSuffix,''),  
               organizationtypeid=@OrganizationTypeId,  
               organizationaccountnumber=Isnull(@OrganizationAccountNumber,''),  
               vip=Isnull(@VIP,''),  
               zipcode=@ZipCode,  
               zipextension=Isnull(@ZipExtension,0),  
               openingtime=Isnull(@OpeningTime,0),  
               businessname=@Businessname,  
               lastmodifiedby = @UserId,  
               lastmodifiedon = @current_date,  
               lastmodifiedipaddress = @IpAddress,  
               isactive = @IsActive,  
               isdeleted = 0  
        WHERE  organizationid = @OrganizationId ;  
          
        --AuditLogs For OrganizationDetails  
        --H
		--Insert into [organizationsdetailLog] value		
		INSERT INTO [dbo].[OrganizationsDetailLog] (
           [OrganizationsDetailId], [OrganizationId], [OrganizationName], [OrganizationDetails], [Email], 
           [MobileNo], [Address], [ImagePath], [ContactPersonFirstName], [ContactPersonMiddleName], 
           [ContactPersonLastName], [ContactPersonEmail], [ContactPersonMobileNo], [CountryId], [StateId], 
           [City], [DatabaseDetailId], [CreatedBy], [CreatedOn], [CreatedIpAddress], [LastModifiedBy], 
           [LastModifiedOn], [LastModifiedIpAddress], [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], 
           [DeletedIpAddress], [ContactPersonSuffix], [OrganizationTypeId], [OrganizationAccountNumber], 
           [VIP], [ZipCode], [ZipExtension], [OpeningTime], [Businessname]
       )
       SELECT 
           od.OrganizationsDetailId, od.OrganizationId, od.OrganizationName, od.OrganizationDetails, od.Email, 
           od.MobileNo, od.Address, od.ImagePath, od.ContactPersonFirstName, od.ContactPersonMiddleName, 
           od.ContactPersonLastName, od.ContactPersonEmail, od.ContactPersonMobileNo, od.CountryId, od.StateId, 
           od.City, od.DatabaseDetailId, od.CreatedBy, od.CreatedOn, od.CreatedIpAddress, od.LastModifiedBy, 
           od.LastModifiedOn, od.LastModifiedIpAddress, od.IsActive, od.IsDeleted, od.DeletedBy, od.DeletedOn, 
           od.DeletedIpAddress, od.ContactPersonSuffix, od.OrganizationTypeId, od.OrganizationAccountNumber, 
           od.VIP, od.ZipCode, od.ZipExtension, od.OpeningTime, od.Businessname
       FROM 
           [dbo].[organizationsdetail] od
       WHERE 
           od.OrganizationId = @OrganizationId;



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

        SELECT 200                                          AS status,  
               'Organization Details updated successfully.' AS [Message],  
               ''   AS errordetail;  
        
      END  
      ELSE  
      BEGIN  
        SELECT 403                               AS status,  
               'Organization Details not found.' AS [Message],  
               ''                                AS errordetail;  
        
      END  
    END  
    ELSE  
    IF (@action = 'D')  
    BEGIN  
      IF EXISTS  
      (  
             SELECT TOP 1  
                    username  
             FROM   dbo.organizations  
             WHERE  organizationid = @OrganizationId )  
      BEGIN 
	    set @oldOrgvalues=
		     (
		     select * from [dbo].[organizations]  WHERE  OrganizationId=@OrganizationId
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )

        UPDATE dbo.organizations  
        SET    lastmodifiedby = @UserId,  
               lastmodifiedon = @current_date,  
               lastmodifiedipaddress = @IpAddress,  
               isactive = 0,  
               isdeleted = 1,  
               deletedby = @UserId,  
               deletedon = @current_date,  
               deletedipaddress = @IpAddress  
        WHERE  organizationid = @OrganizationId ;  
          
        --AuditLogs For Organization  
		--Insert Organization into log table
		INSERT INTO [dbo].[OrganizationsLog] (
         [OrganizationId], [UserName], [Password], [isLoginFirstTime], [Token], 
         [ResetToken], [CreatedBy], [CreatedOn], [CreatedIpAddress], 
         [LastModifiedBy], [LastModifiedOn], [LastModifiedIpAddress], 
         [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], 
         [DeletedIpAddress], [Guid], [UserTimeZone]
        )
        SELECT 
            ci.OrganizationId, ci.UserName, ci.Password, ci.isLoginFirstTime, ci.Token, 
			ci.ResetToken, ci.CreatedBy, ci.CreatedOn, ci.CreatedIpAddress, ci.LastModifiedBy, 
            ci.LastModifiedOn, ci.LastModifiedIpAddress, ci.IsActive, ci.IsDeleted, 
            ci.DeletedBy, ci.DeletedOn, ci.DeletedIpAddress, 
            ci.Guid, ci.UserTimeZone
        FROM 
            dbo.organizations ci
        WHERE 
            ci.OrganizationId = @OrganizationId;
		        
		set @newOrgvalues=
		    (
		    select * from [dbo].[organizations] WHERE  OrganizationId=@OrganizationId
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
        
		set @oldOrgDetailsvalues=
		     (
		     select * from [dbo].[organizationsdetail] WHERE  OrganizationId=@OrganizationId
		     FOR JSON PATH, INCLUDE_NULL_VALUES  
		     )
          
        UPDATE dbo.organizationsdetail  
        SET    lastmodifiedby = @UserId,  
               lastmodifiedon = @current_date,  
               lastmodifiedipaddress = @IpAddress,  
               isactive = 0,  
               isdeleted = 1,  
               deletedby = @UserId,  
               deletedon = @current_date,  
               deletedipaddress = @IpAddress  
        WHERE  organizationid = @OrganizationId ;  
          
        --AuditLogs For OrganizationDetails  
        --H
		--Insert into [organizationsdetailLog] value		
		INSERT INTO [dbo].[OrganizationsDetailLog] (
           [OrganizationsDetailId], [OrganizationId], [OrganizationName], [OrganizationDetails], [Email], 
           [MobileNo], [Address], [ImagePath], [ContactPersonFirstName], [ContactPersonMiddleName], 
           [ContactPersonLastName], [ContactPersonEmail], [ContactPersonMobileNo], [CountryId], [StateId], 
           [City], [DatabaseDetailId], [CreatedBy], [CreatedOn], [CreatedIpAddress], [LastModifiedBy], 
           [LastModifiedOn], [LastModifiedIpAddress], [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], 
           [DeletedIpAddress], [ContactPersonSuffix], [OrganizationTypeId], [OrganizationAccountNumber], 
           [VIP], [ZipCode], [ZipExtension], [OpeningTime], [Businessname]
       )
       SELECT 
           od.OrganizationsDetailId, od.OrganizationId, od.OrganizationName, od.OrganizationDetails, od.Email, 
           od.MobileNo, od.Address, od.ImagePath, od.ContactPersonFirstName, od.ContactPersonMiddleName, 
           od.ContactPersonLastName, od.ContactPersonEmail, od.ContactPersonMobileNo, od.CountryId, od.StateId, 
           od.City, od.DatabaseDetailId, od.CreatedBy, od.CreatedOn, od.CreatedIpAddress, od.LastModifiedBy, 
           od.LastModifiedOn, od.LastModifiedIpAddress, od.IsActive, od.IsDeleted, od.DeletedBy, od.DeletedOn, 
           od.DeletedIpAddress, od.ContactPersonSuffix, od.OrganizationTypeId, od.OrganizationAccountNumber, 
           od.VIP, od.ZipCode, od.ZipExtension, od.OpeningTime, od.Businessname
       FROM 
           [dbo].[organizationsdetail] od
       WHERE 
           od.OrganizationId = @OrganizationId;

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
          
        SELECT 200   AS status,  
               'Organization Details deleted successfully.' AS [Message],  
               ''                                           AS errordetail;  
        
      END  
      ELSE  
      BEGIN  
        SELECT 403                               AS status,  
               'Organization Details not found.' AS [Message],  
               ''                                AS errordetail;  
        
      END  
    END  
  END