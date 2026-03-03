

CREATE     PROCEDURE [dbo].[usp_SaveClientInsuranceDetails]
    @UserId INT,
	@ClientId INT,
	@ClientInsuranceAndSubscriberInfoId INT,
    @InsuranceCompanyName VARCHAR(250),
    @InsuranceCompanyAddress VARCHAR(500),
    @InsuranceIssueDate DATETIME2,
    @InsuranceGroupName VARCHAR(250),
    @InsurancePlanName VARCHAR(250),
    @InsuranceIdNumber VARCHAR(100),
    @PrimaryInsuranceNotes VARCHAR(1000),
    @IsClientAndInsuredPersonSame BIT,
    @InsuranceEndDate DATETIME2,
    @InsuranceID NVARCHAR(MAX),
    @InsuranceTypeId INT,
    @Copay NVARCHAR(MAX),
    @Coinsurance NVARCHAR(MAX),
    @Deductible Bit,
    @InsuranceCompanyId INT,
	@ShowInsuredPerson Bit,
    @InsuranceFrontImageUrl VARCHAR(500),
    @InsuranceBackImageUrl VARCHAR(500),
    @InsuredPersonDetailsInsuredPersonId INT,
    @ClientInsurancesInfoClientInsurancesInfoId INT, 
	@Action varchar(100),
    @ScreenName varchar(300),
	@xml_clientInsuranceDetails XML='',
    
	@VersionId INT = 0,
    @IsActive BIT,
    @IsDeleted BIT,
    @IpAddress VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;    
    DECLARE @currentdate DATETIME2 = GETUTCDATE();    
    DECLARE @guid UNIQUEIDENTIFIER;  
	DECLARE @guidInsurance UNIQUEIDENTIFIER;
    DECLARE @ErrorMessage NVARCHAR(4000);    
    DECLARE @ErrorTable NVARCHAR(100);  
	DECLARE @AuditLogTableId int;

	--DECLARE @oldClientId NVARCHAR(MAX);    DECLARE @oldClientInsuranceAndSubscriberInfoId NVARCHAR(MAX);    DECLARE @oldClientInsurancesInfoClientInsurancesInfoId NVARCHAR(MAX);
 --   DECLARE @oldCoinsurance NVARCHAR(MAX);    DECLARE @oldCopay NVARCHAR(MAX);    DECLARE @oldDeductible NVARCHAR(MAX);    DECLARE @oldInsuranceBackImageUrl NVARCHAR(MAX);    DECLARE @oldInsuranceCompanyAddress NVARCHAR(MAX);
 --   DECLARE @oldInsuranceCompanyId NVARCHAR(MAX);    DECLARE @oldInsuranceCompanyName NVARCHAR(MAX);    DECLARE @oldInsuranceEndDate NVARCHAR(MAX);
 --   DECLARE @oldInsuranceFrontImageUrl NVARCHAR(MAX);    DECLARE @oldInsuranceGroupName NVARCHAR(MAX);    DECLARE @oldInsuranceID NVARCHAR(MAX);    DECLARE @oldInsuranceIdNumber NVARCHAR(MAX);
 --   DECLARE @oldInsuranceIssueDate NVARCHAR(MAX);    DECLARE @oldInsurancePlanName NVARCHAR(MAX);    DECLARE @oldInsuranceTypeId NVARCHAR(MAX);    DECLARE @oldInsuredPersonDetailsInsuredPersonId NVARCHAR(MAX);    DECLARE @oldIsActive NVARCHAR(MAX);
 --   DECLARE @oldIsClientAndInsuredPersonSame NVARCHAR(MAX);   DECLARE @oldIsDeleted NVARCHAR(MAX);
 --   DECLARE @oldPrimaryInsuranceNotes NVARCHAR(MAX);    DECLARE @oldShowInsuredPerson NVARCHAR(MAX);
	DECLARE @oldvalues NVARCHAR(MAX) ='',
    @newvalues NVARCHAR(MAX) ='';

	BEGIN TRY

	-- Start the transaction
        BEGIN TRANSACTION;     


	IF @Action IN ('A', 'U')    
        BEGIN
		IF @Action = 'A'     
            BEGIN    
                SET @guid = NEWID();  
				SET @InsuranceCompanyName = [dbo].[udf_EncryptText](@guid, @InsuranceCompanyName);       
                 SET @InsuranceCompanyAddress = [dbo].[udf_EncryptText](@guid, @InsuranceCompanyAddress);       
                 SET @InsuranceGroupName = [dbo].[udf_EncryptText](@guid, @InsuranceGroupName);   
				 SET @InsurancePlanName = [dbo].[udf_EncryptText](@guid, @InsurancePlanName);       
                 SET @InsuranceIdNumber = [dbo].[udf_EncryptText](@guid, @InsuranceIdNumber);       
                 SET @PrimaryInsuranceNotes = [dbo].[udf_EncryptText](@guid, @PrimaryInsuranceNotes);  

            END    
            ELSE IF @Action = 'U'     
            BEGIN    
                SELECT @guid = [Guid],
				@InsuranceCompanyName = CASE WHEN [dbo].[udf_DecryptText](Guid, InsuranceCompanyName) = @InsuranceCompanyName THEN InsuranceCompanyName ELSE [dbo].[udf_EncryptText](Guid, @InsuranceCompanyName) END,
				@InsuranceCompanyAddress = CASE WHEN [dbo].[udf_DecryptText](Guid, InsuranceCompanyAddress) = @InsuranceCompanyAddress THEN InsuranceCompanyAddress ELSE [dbo].[udf_EncryptText](Guid, @InsuranceCompanyAddress) END,
				@InsuranceGroupName = CASE WHEN [dbo].[udf_DecryptText](Guid, InsuranceGroupName) = @InsuranceGroupName THEN InsuranceGroupName ELSE [dbo].[udf_EncryptText](Guid, @InsuranceGroupName) END,
				@InsurancePlanName = CASE WHEN [dbo].[udf_DecryptText](Guid, InsurancePlanName) = @InsurancePlanName THEN InsurancePlanName ELSE [dbo].[udf_EncryptText](Guid, @InsurancePlanName) END,
				@InsuranceIdNumber = CASE WHEN [dbo].[udf_DecryptText](Guid, InsuranceIdNumber) = @InsuranceIdNumber THEN InsuranceIdNumber ELSE [dbo].[udf_EncryptText](Guid, @InsuranceIdNumber) END,
				@PrimaryInsuranceNotes = CASE WHEN [dbo].[udf_DecryptText](Guid, PrimaryInsuranceNotes) = @PrimaryInsuranceNotes THEN PrimaryInsuranceNotes ELSE [dbo].[udf_EncryptText](Guid, @PrimaryInsuranceNotes) END
				
				FROM pat.ClientInsuranceAndSubscriberInfo WHERE ClientId = @ClientId AND ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId;   
            END  

		      

		 IF @Action = 'A'     
            BEGIN                   			  

				INSERT INTO pat.ClientInsuranceAndSubscriberInfo     
                (    
                ClientId, InsuranceCompanyName, InsuranceCompanyAddress, InsuranceIssueDate, InsuranceGroupName,
			    InsurancePlanName ,InsuranceIdNumber ,PrimaryInsuranceNotes,IsClientAndInsuredPersonSame,
				InsuranceEndDate ,InsuranceID ,InsuranceTypeId, Copay,Coinsurance ,Deductible ,InsuranceCompanyId,
				InsuranceFrontImageUrl,InsuranceBackImageUrl ,
				InsuredPersonDetailsInsuredPersonId, ClientInsurancesInfoClientInsurancesInfoId,ShowInsuredPerson,
				CreatedBy, CreatedOn, CreatedIpAddress,     
                LastModifiedBy, LastModifiedOn, LastModifiedIpAddress, IsActive, IsDeleted,    
                DeletedBy,DeletedOn, DeletedIpAddress,  VersionId, Guid     
                )      
                VALUES     
                (    
                @ClientId, @InsuranceCompanyName, @InsuranceCompanyAddress,@InsuranceIssueDate, @InsuranceGroupName,     
                @InsurancePlanName ,@InsuranceIdNumber ,@PrimaryInsuranceNotes,@IsClientAndInsuredPersonSame,
				@InsuranceEndDate ,@InsuranceID ,@InsuranceTypeId, @Copay,@Coinsurance ,@Deductible ,@InsuranceCompanyId,
				@InsuranceFrontImageUrl,@InsuranceBackImageUrl ,
				@InsuredPersonDetailsInsuredPersonId, @ClientInsurancesInfoClientInsurancesInfoId,@ShowInsuredPerson,
				@UserId, @currentdate, @IpAddress, null,null,null,1, 0,     
                null,null,null,@VersionId + 1, @guid    
                );   
				
				--select @ClientInsuranceAndSubscriberInfoId=ClientInsuranceAndSubscriberInfoId from pat.ClientInsuranceAndSubscriberInfo  
    --            where  ClientId=@ClientId  
    --            and IsActive=1 and IsDeleted=0  
    --            and CreatedOn=@CurrentDate; 

				--Maintain Logs
				set @oldvalues='[]'
		        set @newvalues=
		        (
		        select * from [pat].ClientInsuranceAndSubscriberInfo WHERE  ClientId=@ClientId And InsuranceTypeId=@InsuranceTypeId
		        FOR JSON PATH, INCLUDE_NULL_VALUES  
		        );
 		        
		        Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientInsuranceAndSubscriberInfo]',
		        	@Screen =@ScreenName,
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='ClientInsuranceAndSubscriberInfoId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try
		        Begin Catch		
		        End Catch;

    

            END    
            ELSE IF @Action = 'U'     
            BEGIN    
                set @oldvalues=
		        (
		        select * from [pat].ClientInsuranceAndSubscriberInfo WHERE  ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
				
				UPDATE pat.ClientInsuranceAndSubscriberInfo    
                SET     
                  ClientId = @ClientId, InsuranceCompanyName = @InsuranceCompanyName, InsuranceCompanyAddress = @InsuranceCompanyAddress,     
                  InsuranceIssueDate = @InsuranceIssueDate,InsuranceGroupName=@InsuranceGroupName ,InsurancePlanName = @InsurancePlanName, 
				  InsuranceIdNumber=@InsuranceIdNumber ,PrimaryInsuranceNotes=@PrimaryInsuranceNotes,IsClientAndInsuredPersonSame=@IsClientAndInsuredPersonSame,
				  InsuranceEndDate=@InsuranceEndDate ,InsuranceID=@InsuranceID ,InsuranceTypeId=@InsuranceTypeId,Copay=@Copay,
				  Coinsurance=@Coinsurance ,Deductible=@Deductible ,InsuranceCompanyId=@InsuranceCompanyId,
				  InsuranceFrontImageUrl=@InsuranceFrontImageUrl,InsuranceBackImageUrl =@InsuranceBackImageUrl,ShowInsuredPerson=@ShowInsuredPerson,
				  InsuredPersonDetailsInsuredPersonId=@InsuredPersonDetailsInsuredPersonId, ClientInsurancesInfoClientInsurancesInfoId=@ClientInsurancesInfoClientInsurancesInfoId,
				  LastModifiedBy = @UserId, LastModifiedOn = @currentdate, LastModifiedIpAddress = @IpAddress, 
				  IsActive = @IsActive, IsDeleted = 0  ,  VersionId=VersionId + 1             
				  
                  WHERE ClientId = @ClientId AND ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId;   
				  
				  --Maintain Logs
                  INSERT INTO [pat].[ClientInsuranceAndSubscriberInfoLog]      
                  (      
                      [ClientInsuranceAndSubscriberInfoId], [ClientId], [InsuranceCompanyName], [InsuranceCompanyAddress], [InsuranceIssueDate], 
                      [InsuranceGroupName], [InsurancePlanName], [InsuranceIdNumber], [PrimaryInsuranceNotes], [IsClientAndInsuredPersonSame], 
                      [InsuredPersonDetailsInsuredPersonId], [InsuranceFrontImageUrl], [InsuranceBackImageUrl], [ClientInsurancesInfoClientInsurancesInfoId], 
                      [InsuranceEndDate], [InsuranceID], [InsuranceTypeId], 
                      [Coinsurance], [Copay], [Deductible], [InsuranceCompanyId], [ShowInsuredPerson], 
			      	[CreatedBy], [CreatedOn], [CreatedIpAddress], [LastModifiedBy], [LastModifiedOn], [LastModifiedIpAddress], 
                      [IsActive], [IsDeleted], [DeletedBy], [DeletedOn], [DeletedIpAddress],[VersionId], [Guid]
                  )      
                  SELECT      
                      ci.[ClientInsuranceAndSubscriberInfoId], ci.[ClientId], ci.[InsuranceCompanyName], ci.[InsuranceCompanyAddress], ci.[InsuranceIssueDate], 
                      ci.[InsuranceGroupName], ci.[InsurancePlanName], ci.[InsuranceIdNumber], ci.[PrimaryInsuranceNotes], ci.[IsClientAndInsuredPersonSame], 
                      ci.[InsuredPersonDetailsInsuredPersonId], ci.[InsuranceFrontImageUrl], ci.[InsuranceBackImageUrl], ci.[ClientInsurancesInfoClientInsurancesInfoId], 
                      ci.[InsuranceEndDate], ci.[InsuranceID], ci.[InsuranceTypeId], 
                      ci.[Coinsurance], ci.[Copay], ci.[Deductible], ci.[InsuranceCompanyId], ci.[ShowInsuredPerson],
			      	ci.[CreatedBy], ci.[CreatedOn], ci.[CreatedIpAddress], ci.[LastModifiedBy], ci.[LastModifiedOn], ci.[LastModifiedIpAddress], 
                      ci.[IsActive], ci.[IsDeleted], ci.[DeletedBy], ci.[DeletedOn], ci.[DeletedIpAddress],ci.[VersionId] - 1, ci.[Guid]       
                  FROM          
                      [pat].[ClientInsuranceAndSubscriberInfo] ci     
                  WHERE 
                     ci.[ClientInsuranceAndSubscriberInfoId] = @ClientInsuranceAndSubscriberInfoId; 


			   ------------------------------------------
			   set @newvalues=
		        (
		        select * from [pat].ClientInsuranceAndSubscriberInfo WHERE  ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
				Begin Try
		        	Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientInsuranceAndSubscriberInfo]',
		        	@Screen =@ScreenName,
		        	@oldvalues = @oldvalues,
		        	@newvalues =@newvalues ,
		        	@uniquekey ='ClientInsuranceAndSubscriberInfoId',
		        	@UserId =@UserId,
		        	@IpAddress=@IpAddress;
		        End Try
		        Begin Catch		
		        End Catch;		       


			 


            END 

			


		END

      --CLient Inusrance Details
	  
	  SET @guidInsurance = NEWID();
	  if @ClientInsuranceAndSubscriberInfoId=0
	  Begin
	 
	        Select @ClientInsuranceAndSubscriberInfoId=ClientInsuranceAndSubscriberInfoId 
	        from [pat].[ClientInsuranceAndSubscriberInfo]
			where ClientId=@ClientId And InsuranceTypeId=@InsuranceTypeId
	 
	 End
				
	  DROP TABLE IF EXISTS #tmp_clientInsuranceDetails;    
            
       CREATE TABLE #tmp_insuredPersonDetails      
        (          
            InsuredPersonId INT, ClientId INT,
			--ClientInsuranceAndSubscriberInfoId INT ,
			InsuredPersonFirstName NVARCHAR(300), 
            InsuredPersonLastName NVARCHAR(300), InsuredPersonMiddleName NVARCHAR(300), 
            InsuredPersonGenderId INT, InsuredPersonBirthDate DATETIME, InsuredPersonPhone NVARCHAR(300), RelationshipId INT, 
            InsuredPersonAddress NVARCHAR(500), InsuredPersonApartmentOrUnit NVARCHAR(300), CountryId INT, CityName NVARCHAR(300), 
            StateId INT, SuffixId INT, ZipCode NVARCHAR(50), 
            IsActive BIT,IsDeleted BIT       
        );    
       
       INSERT INTO #tmp_insuredPersonDetails
       (          
          InsuredPersonId, ClientId,
		  --ClientInsuranceAndSubscriberInfoId, 
		  InsuredPersonFirstName, InsuredPersonLastName, 
          InsuredPersonMiddleName, InsuredPersonGenderId, InsuredPersonBirthDate, 
          InsuredPersonPhone, RelationshipId, InsuredPersonAddress, InsuredPersonApartmentOrUnit, 
          CountryId, CityName, StateId, SuffixId, ZipCode, 
          IsActive, IsDeleted        
       )          
       SELECT      
           t.n.value('InsuredPersonId[1]', 'int') AS InsuredPersonId,    
           t.n.value('ClientId[1]', 'int') AS ClientId,  
		   --t.n.value('ClientInsuranceAndSubscriberInfoId[1]', 'int') AS ClientInsuranceAndSubscriberInfoId,
           t.n.value('InsuredPersonFirstName[1]', 'NVARCHAR(300)') AS InsuredPersonFirstName,    
           t.n.value('InsuredPersonLastName[1]', 'NVARCHAR(300)') AS InsuredPersonLastName,    
           t.n.value('InsuredPersonMiddleName[1]', 'NVARCHAR(300)') AS InsuredPersonMiddleName,    
           t.n.value('InsuredPersonGenderId[1]', 'int') AS InsuredPersonGenderId,    
           t.n.value('InsuredPersonBirthDate[1]', 'DATETIME') AS InsuredPersonBirthDate,    
           t.n.value('InsuredPersonPhone[1]', 'NVARCHAR(300)') AS InsuredPersonPhone,    
           t.n.value('RelationshipId[1]', 'int') AS RelationshipId,    
           t.n.value('InsuredPersonAddress[1]', 'NVARCHAR(500)') AS InsuredPersonAddress,    
           t.n.value('InsuredPersonApartmentOrUnit[1]', 'NVARCHAR(300)') AS InsuredPersonApartmentOrUnit,    
           t.n.value('CountryId[1]', 'int') AS CountryId,    
           t.n.value('CityName[1]', 'NVARCHAR(300)') AS CityName,    
           t.n.value('StateId[1]', 'int') AS StateId,    
           t.n.value('SuffixId[1]', 'int') AS SuffixId,    
           t.n.value('ZipCode[1]', 'NVARCHAR(50)') AS ZipCode,    
           t.n.value('IsActive[1]', 'bit') AS IsActive,    
           t.n.value('IsDeleted[1]', 'bit') AS IsDeleted       
       FROM     
           @xml_clientInsuranceDetails.nodes('/ArrayOfInsuredPersonDetailsDto/InsuredPersonDetailsDto') AS t(n);
    
	--Adding Value in Table
	IF Exists (Select top 1 t.InsuredPersonFirstName FROM #tmp_insuredPersonDetails t
        WHERE t.InsuredPersonId = 0 )
	BEGIN
	INSERT INTO pat.InsuredPersonDetails       
        (          
            ClientId, ClientInsuranceAndSubscriberInfoId,InsuredPersonFirstName, InsuredPersonLastName, InsuredPersonMiddleName, InsuredPersonGenderId, 
            InsuredPersonBirthDate, InsuredPersonPhone, RelationshipId, InsuredPersonAddress, InsuredPersonApartmentOrUnit, 
            CountryId, CityName, StateId, SuffixId, ZipCode, CreatedBy, CreatedOn, CreatedIpAddress, IsActive, IsDeleted, VersionId, Guid
        )           
        SELECT
            @ClientId,
		    @ClientInsuranceAndSubscriberInfoId,
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonFirstName) ,
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonLastName)  ,
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonMiddleName),
            t.InsuredPersonGenderId,
			t.InsuredPersonBirthDate,
            --[dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonBirthDate),
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonPhone),
            t.RelationshipId,
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonAddress)        ,
            [dbo].[udf_EncryptText](@guidInsurance, t.InsuredPersonApartmentOrUnit),
            t.CountryId,
            [dbo].[udf_EncryptText](@guidInsurance, t.CityName) , 
            t.StateId,
            t.SuffixId,
            [dbo].[udf_EncryptText](@guidInsurance, t.ZipCode)   ,
            @userId,
            @currentDate,
            @IpAddress,
            t.IsActive,
            t.IsDeleted,
            1,  -- VersionId
            @guidInsurance
        FROM #tmp_insuredPersonDetails t
        WHERE t.InsuredPersonId = 0; 

	set @oldvalues='[]'	
	set @newvalues=
	(
	select * from [pat].InsuredPersonDetails WHERE  ClientId=@ClientId  And ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId
	FOR JSON PATH, INCLUDE_NULL_VALUES  
	);
 	
	Begin Try
		Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[InsuredPersonDetails]',
		@Screen =@ScreenName,
		@oldvalues = @oldvalues,
		@newvalues =@newvalues ,
		@uniquekey ='InsuredPersonId',
		@UserId =@UserId,
		@IpAddress=@IpAddress;
	End Try
	Begin Catch		
	End Catch;
	
	END--If END
	
	ELSE
	BEGIN
	set @oldvalues=
		        (
		        select * from pat.InsuredPersonDetails WHERE  ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId
				FOR JSON PATH, INCLUDE_NULL_VALUES  
		        )
	
	UPDATE pa
        SET
		    pa.ClientInsuranceAndSubscriberInfoId = @ClientInsuranceAndSubscriberInfoId,
			pa.InsuredPersonFirstName = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonFirstName) = t.InsuredPersonFirstName THEN pa.InsuredPersonFirstName ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonFirstName) END,
            pa.InsuredPersonLastName = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonLastName) = t.InsuredPersonLastName THEN pa.InsuredPersonLastName ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonLastName) END,
            pa.InsuredPersonMiddleName = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonMiddleName) = t.InsuredPersonMiddleName THEN pa.InsuredPersonMiddleName ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonMiddleName) END,
            pa.InsuredPersonPhone = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonPhone) = t.InsuredPersonPhone THEN pa.InsuredPersonPhone ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonPhone) END,
            pa.InsuredPersonAddress = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonAddress) = t.InsuredPersonAddress THEN pa.InsuredPersonAddress ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonAddress) END,
            pa.InsuredPersonApartmentOrUnit = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonApartmentOrUnit) = t.InsuredPersonApartmentOrUnit THEN pa.InsuredPersonApartmentOrUnit ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonApartmentOrUnit) END,
            pa.CityName = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.CityName) = t.CityName THEN pa.CityName ELSE [dbo].[udf_EncryptText](pa.Guid, t.CityName) END,
            pa.ZipCode = CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.ZipCode) = t.ZipCode THEN pa.ZipCode ELSE [dbo].[udf_EncryptText](pa.Guid, t.ZipCode) END,            
            pa.InsuredPersonGenderId = t.InsuredPersonGenderId,
            pa.InsuredPersonBirthDate = t.InsuredPersonBirthDate,
			--CASE WHEN [dbo].[udf_DecryptText](pa.Guid, pa.InsuredPersonBirthDate) = t.InsuredPersonBirthDate THEN pa.InsuredPersonBirthDate ELSE [dbo].[udf_EncryptText](pa.Guid, t.InsuredPersonBirthDate) END,      
			pa.RelationshipId = t.RelationshipId,
            pa.CountryId = t.CountryId,
            pa.StateId = t.StateId,
            pa.SuffixId = t.SuffixId,
			pa.LastModifiedBy = @userId,
            pa.LastModifiedOn = @currentDate,
            pa.LastModifiedIpAddress = @IpAddress,
            pa.IsActive = t.IsActive,
            pa.IsDeleted = t.IsDeleted,
            pa.VersionId = pa.VersionId + 1,			
            -- Conditional update for deletion information
            pa.DeletedBy = CASE WHEN t.IsDeleted = 1 THEN @userId ELSE NULL END,
            pa.DeletedOn = CASE WHEN t.IsDeleted = 1 THEN @currentDate ELSE NULL END,
            pa.DeletedIpAddress = CASE WHEN t.IsDeleted = 1 THEN @IpAddress ELSE NULL END
        FROM
            pat.InsuredPersonDetails pa
        JOIN
            #tmp_insuredPersonDetails t
        ON
            pa.InsuredPersonId = t.InsuredPersonId AND pa.ClientId = @ClientId
        WHERE
            t.InsuredPersonId != 0; 

--Maintain logs
		set @newvalues=
	(
	select * from [pat].InsuredPersonDetails WHERE  ClientId=@ClientId  And ClientInsuranceAndSubscriberInfoId=@ClientInsuranceAndSubscriberInfoId
	FOR JSON PATH, INCLUDE_NULL_VALUES  
	);
 	
	Begin Try
		Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[InsuredPersonDetails]',
		@Screen =@ScreenName,
		@oldvalues = @oldvalues,
		@newvalues =@newvalues ,
		@uniquekey ='InsuredPersonId',
		@UserId =@UserId,
		@IpAddress=@IpAddress;
	End Try
	Begin Catch		
	End Catch;
			       



	END

        
		
		-- Updating existing records

      --  UPDATE pa
      --  SET
		    --pa.ClientInsuranceAndSubscriberInfoId = @ClientInsuranceAndSubscriberInfoId,
      --      pa.InsuredPersonFirstName = [dbo].[udf_EncryptText](GUID, t.InsuredPersonFirstName),
      --      pa.InsuredPersonLastName = [dbo].[udf_EncryptText](GUID, t.InsuredPersonLastName),
      --      pa.InsuredPersonMiddleName = [dbo].[udf_EncryptText](GUID, t.InsuredPersonMiddleName),
      --      pa.InsuredPersonGenderId = t.InsuredPersonGenderId,
      --      pa.InsuredPersonBirthDate = t.InsuredPersonBirthDate,
      --      pa.InsuredPersonPhone = [dbo].[udf_EncryptText](GUID, t.InsuredPersonPhone),
      --      pa.RelationshipId = t.RelationshipId,
      --      pa.InsuredPersonAddress = [dbo].[udf_EncryptText](GUID, t.InsuredPersonAddress),
      --      pa.InsuredPersonApartmentOrUnit = [dbo].[udf_EncryptText](GUID, t.InsuredPersonApartmentOrUnit),
      --      pa.CountryId = t.CountryId,
      --      pa.CityName = [dbo].[udf_EncryptText](GUID, t.CityName),
      --      pa.StateId = t.StateId,
      --      pa.SuffixId = t.SuffixId,
      --      pa.ZipCode = [dbo].[udf_EncryptText](GUID, t.ZipCode),
      --      pa.LastModifiedBy = @userId,
      --      pa.LastModifiedOn = @currentDate,
      --      pa.LastModifiedIpAddress = @IpAddress,
      --      pa.IsActive = t.IsActive,
      --      pa.IsDeleted = t.IsDeleted,
      --      pa.VersionId = pa.VersionId + 1,			
      --      -- Conditional update for deletion information
      --      pa.DeletedBy = CASE WHEN t.IsDeleted = 1 THEN @userId ELSE NULL END,
      --      pa.DeletedOn = CASE WHEN t.IsDeleted = 1 THEN @currentDate ELSE NULL END,
      --      pa.DeletedIpAddress = CASE WHEN t.IsDeleted = 1 THEN @IpAddress ELSE NULL END
      --  FROM
      --      pat.InsuredPersonDetails pa
      --  JOIN
      --      #tmp_insuredPersonDetails t
      --  ON
      --      pa.InsuredPersonId = t.InsuredPersonId AND pa.ClientId = @ClientId
      --  WHERE
      --      t.InsuredPersonId != 0;  

	     
		

    IF @Action = 'A'
	BEGIN
         SELECT 200 AS Status, 'Insurance detail added successfully ' AS [Message],'' AS ErrorDetail;; 
	END
	ELSE IF @Action = 'U'
	BEGIN
         SELECT 200 AS Status, 'Insurance detail Updated successfully ' AS [Message],'' AS ErrorDetail;; 
	END
	 
	 -- Commit the transaction if everything is successful
        COMMIT TRANSACTION;
	End Try
	BEGIN CATCH    
        SET @ErrorMessage = ERROR_MESSAGE();    
        SET @ErrorTable = ERROR_PROCEDURE();    
       
	   ROLLBACK TRANSACTION;  
       
	   SELECT 500 AS STATUS
			, 'Something went wrong. Request cannot be processed.' AS [Message]
			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess; 
	 
	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
	 source,created_datetime,created_by)
	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
	 ERROR_PROCEDURE(),@CurrentDate,@UserId;

    END CATCH 	
END