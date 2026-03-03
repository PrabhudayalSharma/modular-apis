



  
CREATE       PROCEDURE [dbo].[usp_SaveClientAddressContactDetails]     
    @UserId INT,    
    @ClientId INT,    
    @ClientAddressContactInfoId INT,    
    @PrimaryAddress NVARCHAR(555),    
    @AptOrUnit NVARCHAR(300),    
    @CityName NVARCHAR(300),    
    @StateId INT,    
    @ZipCode NVARCHAR(200),    
    @PrimaryAction NVARCHAR(100),    
    
    @ClientMailingAddressId INT,    
    @MailingAddress NVARCHAR(555),    
    @MailingAptOrUnit NVARCHAR(300),    
    @MailingCityName NVARCHAR(300),    
    @MailingStateId INT,    
    @MailingZipCode NVARCHAR(200),    
    @MailingAction NVARCHAR(500),    
    @SameAsPrimaryAddress BIT,    
    @ScreenName Varchar(300),

    @xml_clientsContactInfoDetails XML,    
        
    @VersionId INT = 0,    
    @IsActive BIT,    
    @IsDeleted BIT,    
    @IpAddress NVARCHAR(500)         
AS    
BEGIN    
    SET NOCOUNT ON;    
    DECLARE @currentdate DATETIME2 = GETUTCDATE();    
    DECLARE @guid UNIQUEIDENTIFIER;    
    DECLARE @ErrorMessage NVARCHAR(4000);    
    DECLARE @ErrorTable NVARCHAR(100);    
    DECLARE   
    @oldvalues NVARCHAR(MAX) ='',  
    @newvalues NVARCHAR(MAX) ='';  
    
    BEGIN TRY    
      BEGIN TRANSACTION  
        -- Add or Update Primary Address    
        IF @PrimaryAction IN ('A', 'U')    
        BEGIN    
            IF @PrimaryAction = 'A'     
            BEGIN    
                SET @guid = NEWID(); 
				SET @PrimaryAddress = [dbo].[udf_EncryptText](@guid, @PrimaryAddress);       
                SET @AptOrUnit = [dbo].[udf_EncryptText](@guid, @AptOrUnit);       
                SET @CityName = [dbo].[udf_EncryptText](@guid, @CityName); 
            END    
            ELSE IF @PrimaryAction = 'U'     
            BEGIN    
                SELECT @guid = [Guid],
				@PrimaryAddress = CASE WHEN [dbo].[udf_DecryptText](Guid, PrimaryAddress) = @PrimaryAddress THEN PrimaryAddress ELSE [dbo].[udf_EncryptText](Guid, @PrimaryAddress) END,
                @AptOrUnit = CASE WHEN [dbo].[udf_DecryptText](Guid, AptOrUnit) = @AptOrUnit THEN AptOrUnit ELSE [dbo].[udf_EncryptText](Guid, @AptOrUnit) END,
	            @CityName = CASE WHEN [dbo].[udf_DecryptText](Guid, CityName) = @CityName THEN CityName ELSE [dbo].[udf_EncryptText](Guid, @CityName) END
				FROM pat.ClientAddressContactInfo WHERE ClientId = @ClientId;    
            END    
    


               
    
            IF @PrimaryAction = 'A'     
            BEGIN    
                INSERT INTO pat.ClientAddressContactInfo     
                (    
                ClientId, PrimaryAddress, AptOrUnit, CityName, StateId, ZipCode, CreatedBy, CreatedOn, CreatedIpAddress,     
                LastModifiedBy, LastModifiedOn, LastModifiedIpAddress, IsActive, IsDeleted,    
                DeletedBy,DeletedOn, DeletedIpAddress,  VersionId, Guid     
                )      
                VALUES     
                (    
                @ClientId, @PrimaryAddress, @AptOrUnit, @CityName, @StateId,     
                @ZipCode, @UserId, @currentdate, @IpAddress, null,null,null,1, 0,     
                null,null,null,@VersionId + 1, @guid    
                );  
      
    --Maintain Logs  
    set @oldvalues='[]'  
          set @newvalues=  
          (  
          select * from [pat].ClientAddressContactInfo WHERE  ClientId=@ClientId   
          FOR JSON PATH, INCLUDE_NULL_VALUES    
          );  
             
          Begin Try  
           Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAddressContactInfo]',  
           @Screen =@ScreenName,  
           @oldvalues = @oldvalues,  
           @newvalues =@newvalues ,  
           @uniquekey ='ClientAddressContactInfoId',  
           @UserId =@UserId,  
           @IpAddress=@IpAddress;  
          End Try  
          Begin Catch    
          End Catch;  
  
  
  
                --SELECT 200 AS Status, 'Primary Address Details saved successfully.' AS [Message], '' AS ErrorDetail;    
            END      
            ELSE IF @PrimaryAction = 'U'     
            BEGIN    
  
       set @oldvalues=  
          (  
          select * from [pat].ClientAddressContactInfo WHERE  ClientId=@ClientId   
    FOR JSON PATH, INCLUDE_NULL_VALUES    
          )  
  
                UPDATE pat.ClientAddressContactInfo    
                SET     
                  PrimaryAddress = @PrimaryAddress, AptOrUnit = @AptOrUnit, CityName = @CityName,     
                  StateId = @StateId, ZipCode = @ZipCode, LastModifiedBy = @UserId,     
                  LastModifiedOn = @currentdate, LastModifiedIpAddress = @IpAddress, IsActive = @IsActive, IsDeleted = 0  ,  
                  VersionId=VersionId + 1             
               WHERE ClientAddressContactInfoId = @ClientAddressContactInfoId   
               And ClientId = @ClientId;    
  
      --Maintain Primary Address Logs  
        
       Insert into  [pat].[ClientAddressContactInfoLog]      
                (      
                [ClientAddressContactInfoId], ClientId, PrimaryAddress, AptOrUnit, CityName, StateId, ZipCode,      
                [CreatedBy] , [CreatedOn] , [CreatedIpAddress], [LastModifiedBy] , [LastModifiedOn] , [LastModifiedIpAddress] ,      
                [IsActive]  , [IsDeleted]  , [DeletedBy]  , [DeletedOn] , [DeletedIpAddress] ,      
                [VersionId] , [Guid]         
                )      
                Select       
                agd.[ClientAddressContactInfoId], agd.ClientId, agd.PrimaryAddress, agd.AptOrUnit,agd. CityName,agd. StateId, agd.ZipCode,   
                agd.[CreatedBy] , agd.[CreatedOn] , agd.[CreatedIpAddress], agd.[LastModifiedBy] , agd.[LastModifiedOn] , agd.[LastModifiedIpAddress] ,      
                agd.[IsActive]  , agd.[IsDeleted]  , agd.[DeletedBy]  , agd.[DeletedOn] , agd.[DeletedIpAddress]  ,      
                agd.[VersionId]-1 , agd.[Guid]       
                      
                FROM          
                    [pat].ClientAddressContactInfo agd     
                WHERE ClientAddressContactInfoId = @ClientAddressContactInfoId;   
  
    -----------------------------------------------------------------------------  
    set @newvalues=  
          (  
          select * from [pat].ClientAddressContactInfo WHERE  ClientId=@ClientId   
          FOR JSON PATH, INCLUDE_NULL_VALUES    
          );  
             
          Begin Try  
           Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientAddressContactInfo]',  
           @Screen =@ScreenName,  
           @oldvalues = @oldvalues,  
           @newvalues =@newvalues ,  
           @uniquekey ='ClientAddressContactInfoId',  
           @UserId =@UserId,  
           @IpAddress=@IpAddress;  
          End Try  
          Begin Catch    
          End Catch;  
  
  
                --SELECT 200 AS Status, 'Primary Address Details updated successfully.' AS [Message], '' AS ErrorDetail;    
            END    
        END    
    
        
    
         --Add or Update Mailing Address    
        IF @MailingAction IN ('A', 'U')    
        BEGIN    
            IF @MailingAction = 'A'     
            BEGIN    
                SET @guid = NEWID();
				SET @MailingAddress = [dbo].[udf_EncryptText](@guid, @MailingAddress);       
                SET @MailingAptOrUnit = [dbo].[udf_EncryptText](@guid, @MailingAptOrUnit);       
                SET @MailingCityName = [dbo].[udf_EncryptText](@guid, @MailingCityName); 
            END    
            ELSE IF @MailingAction = 'U'     
            BEGIN    
                SELECT @guid = [Guid] ,
				@MailingAddress = CASE WHEN [dbo].[udf_DecryptText](Guid, MailingAddress) = @MailingAddress THEN MailingAddress ELSE [dbo].[udf_EncryptText](Guid, @MailingAddress) END,
                @MailingAptOrUnit = CASE WHEN [dbo].[udf_DecryptText](Guid, MailingAptOrUnit) = @MailingAptOrUnit THEN MailingAptOrUnit ELSE [dbo].[udf_EncryptText](Guid, @MailingAptOrUnit) END,
	            @MailingCityName = CASE WHEN [dbo].[udf_DecryptText](Guid, MailingCityName) = @MailingCityName THEN MailingCityName ELSE [dbo].[udf_EncryptText](Guid, @MailingCityName) END
				
				FROM pat.ClientMailingAddress WHERE ClientId = @ClientId;    
            END    
    
               
    
            IF @MailingAction = 'A'     
            BEGIN    
                INSERT INTO pat.ClientMailingAddress     
                (    
                    ClientId, MailingAddress, MailingAptOrUnit, MailingCityName, MailingStateId, MailingZipCode, CreatedBy, CreatedOn, CreatedIpAddress,     
                 IsActive, IsDeleted, SameAsPrimaryAddress,VersionId, Guid    
                )      
                VALUES   
    (    
                 @ClientId, @MailingAddress, @MailingAptOrUnit, @MailingCityName, @MailingStateId,     
                 @MailingZipCode, @UserId, @currentdate, @IpAddress, 1, 0, @SameAsPrimaryAddress,@VersionId + 1, @guid    
                 );    
       
     --Maintain Logs  
    set @oldvalues='[]'  
          set @newvalues=  
          (  
          select * from [pat].ClientMailingAddress WHERE  ClientId=@ClientId   
          FOR JSON PATH, INCLUDE_NULL_VALUES    
          );  
             
   Begin Try  
           Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientMailingAddress]',  
           @Screen =@ScreenName,  
           @oldvalues = @oldvalues,  
           @newvalues =@newvalues ,  
           @uniquekey ='ClientMailingAddressId',  
           @UserId =@UserId,  
           @IpAddress=@IpAddress;  
          End Try  
          Begin Catch    
          End Catch;  
  
  
  
                --SELECT 200 AS Status, 'Mailing Address Details saved successfully.' AS [Message], '' AS ErrorDetail;    
            END      
            ELSE IF @MailingAction = 'U'     
            BEGIN    
  
       set @oldvalues=  
          (  
          select * from [pat].ClientMailingAddress WHERE  ClientId=@ClientId   
    FOR JSON PATH, INCLUDE_NULL_VALUES    
          )  
  
  
                UPDATE pat.ClientMailingAddress    
                SET     
                    MailingAddress = @MailingAddress, MailingAptOrUnit = @MailingAptOrUnit, MailingCityName = @MailingCityName,     
                    MailingStateId = @MailingStateId, MailingZipCode = @MailingZipCode, SameAsPrimaryAddress=@SameAsPrimaryAddress,    
                    LastModifiedBy = @UserId, LastModifiedOn = @currentdate, LastModifiedIpAddress = @IpAddress,    
                    IsActive = @IsActive, IsDeleted = 0 ,  
     VersionId=VersionId + 1	
                WHERE ClientMailingAddressId = @ClientMailingAddressId   
                    And ClientId = @ClientId;  
       
             ---Maintain Mailing Address Logs  
         Insert into  [pat].[ClientMailingAddressLog]      
                (      
                [ClientMailingAddressId], ClientId, MailingAddress, MailingAptOrUnit, MailingCityName, MailingStateId, MailingZipCode,  
    SameAsPrimaryAddress,  
                [CreatedBy] , [CreatedOn] , [CreatedIpAddress], [LastModifiedBy] , [LastModifiedOn] , [LastModifiedIpAddress] ,      
                [IsActive]  , [IsDeleted]  , [DeletedBy]  , [DeletedOn] , [DeletedIpAddress] ,      
                [VersionId] , [Guid]         
                )      
                Select       
                agd.[ClientMailingAddressId], agd.ClientId, agd.MailingAddress, agd.MailingAptOrUnit, agd.MailingCityName, agd.MailingStateId, agd.MailingZipCode,  
    agd.SameAsPrimaryAddress,  
                agd.[CreatedBy] , agd.[CreatedOn] , agd.[CreatedIpAddress], agd.[LastModifiedBy] , agd.[LastModifiedOn] , agd.[LastModifiedIpAddress] ,      
                agd.[IsActive]  , agd.[IsDeleted]  , agd.[DeletedBy]  , agd.[DeletedOn] , agd.[DeletedIpAddress]  ,      
                agd.[VersionId]-1 , agd.[Guid]       
                      
                FROM          
                    [pat].ClientMailingAddress agd     
                WHERE ClientMailingAddressId = @ClientMailingAddressId;   
      
    ---------------------------------------------------------------------------  
      
          set @newvalues=  
          (  
          select * from [pat].ClientMailingAddress WHERE  ClientId=@ClientId   
          FOR JSON PATH, INCLUDE_NULL_VALUES    
          );  
             
          Begin Try  
           Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[pat].[ClientMailingAddress]',  
           @Screen =@ScreenName,  
           @oldvalues = @oldvalues,  
           @newvalues =@newvalues ,  
           @uniquekey ='ClientMailingAddressId',  
           @UserId =@UserId,  
           @IpAddress=@IpAddress;  
          End Try  
          Begin Catch    
          End Catch;  
                    
             --SELECT 200 AS Status, 'Mailing Address Details updated successfully.' AS [Message], '' AS ErrorDetail;    
            END    
        END    
    
        
    
        -- Add or Update Address & Contact info    
        DROP TABLE IF EXISTS #tmp_ClientContactInfo;    
            
        CREATE TABLE #tmp_ClientContactInfo          
        (          
            ClientContactInfoId INT, [ClientId] INT, ContactTypeId INT, SecondaryContactTypeId INT,     
            Phone NVARCHAR(300), SecondaryPhone NVARCHAR(300), PreferenceId INT, PrimaryEmail NVARCHAR(300), SecondaryEmail NVARCHAR(300),    
            AppointmentRemindersId NVARCHAR(300),IsActive bit ,IsDeleted bit       
        );    
    
        INSERT INTO #tmp_ClientContactInfo    
        (          
            ClientContactInfoId, [ClientId], ContactTypeId, SecondaryContactTypeId,     
            Phone, SecondaryPhone, PreferenceId, PrimaryEmail, SecondaryEmail,    
            AppointmentRemindersId,IsActive  ,IsDeleted        
        )          
        SELECT      
            REPLACE(t.n.value('ClientContactInfoId[1]', 'int'), '''', '') AS ClientContactInfoId,    
            REPLACE(t.n.value('ClientId[1]', 'int'), '''', '') AS [ClientId],    
            REPLACE(t.n.value('ContactTypeId[1]', 'int'), '''', '') AS ContactTypeId,    
            REPLACE(t.n.value('SecondaryContactTypeId[1]', 'int'), '''', '') AS SecondaryContactTypeId,    
            REPLACE(t.n.value('Phone[1]', 'NVARCHAR(MAX)'), '''', '') AS Phone,    
            REPLACE(t.n.value('SecondaryPhone[1]', 'NVARCHAR(MAX)'), '''', '') AS SecondaryPhone,    
            REPLACE(t.n.value('PreferenceId[1]', 'int'), '''', '') AS PreferenceId,    
            REPLACE(t.n.value('PrimaryEmail[1]', 'NVARCHAR(MAX)'), '''', '') AS PrimaryEmail,    
            REPLACE(t.n.value('SecondaryEmail[1]', 'NVARCHAR(MAX)'), '''', '') AS SecondaryEmail,    
            REPLACE(t.n.value('AppointmentRemindersId[1]', 'NVARCHAR(MAX)'), '''', '') AS AppointmentRemindersId,                
   REPLACE(t.n.value('IsActive[1]', 'bit'), '''', '') AS [IsActive]  ,        
            REPLACE(t.n.value('IsDeleted[1]', 'bit'), '''', '') AS [IsDeleted]       
        FROM     
            @xml_clientsContactInfoDetails.nodes('/ArrayOfClientsContactInfoDto/ClientsContactInfoDto') as t(n);       
           
    SET @guid = NEWID();
	 --H
	 DECLARE @NewContactInfoIds TABLE (OldContactInfoId INT, NewContactInfoId INT);  
     DECLARE @ContactInfoIds NVARCHAR(MAX); 
   
   --this is used to update active and delete value based on clientId and ClientContactInfoId which is not present in xml        
     UPDATE agd            
     SET   
         agd.LastModifiedBy = @userid,                
         agd.LastModifiedOn = @currentdate,                
         agd.LastModifiedIpAddress = @IpAddress,     
         agd.VersionId = agd.VersionId + 1,    
         agd.IsActive = 0,        
         agd.IsDeleted = 1,  
         agd.DeletedBy = @userid,            
         agd.DeletedOn = @currentdate,            
         agd.DeletedIpAddress = @IpAddress            
     FROM pat.ClientContactInfo agd                  
     LEFT JOIN #tmp_ClientContactInfo t                  
     ON agd.ClientContactInfoId = t.ClientContactInfoId             
     WHERE agd.ClientId = @ClientId                
     AND t.ClientContactInfoId IS NULL  
	
	if Exists(Select top 1 PrimaryEmail  FROM #tmp_ClientContactInfo  WHERE ClientContactInfoId = 0)
	BEGIN

	INSERT INTO pat.ClientContactInfo       
        (          
         ClientId, ContactTypeId , SecondaryContactTypeId ,     
   Phone, SecondaryPhone , PreferenceId , PrimaryEmail , SecondaryEmail , AppointmentRemindersId,         
         CreatedBy, CreatedOn, CreatedIpAddress,          
         IsActive, IsDeleted,VersionId, Guid          
        ) 
		OUTPUT INSERTED.ClientContactInfoId INTO @NewContactInfoIds(NewContactInfoId)  
        SELECT  @ClientId          
          , t.ContactTypeId          
          , t.SecondaryContactTypeId          
          , [dbo].[udf_EncryptText](@guid, t.Phone)        
          , [dbo].[udf_EncryptText](@guid, t.SecondaryPhone)      
    , t.PreferenceId    
    , [dbo].[udf_EncryptText](@guid, t.PrimaryEmail)     
    , [dbo].[udf_EncryptText](@guid, t.SecondaryEmail)    
    , t.AppointmentRemindersId    
          , @userid          
          , @currentdate          
          , @IpAddress [CreatedIpAddress]          
          , 1 [IsActive]          
          , 0 [IsDeleted]          
          , 1 [VersionId]          
          , @guid          
        FROM #tmp_ClientContactInfo t          
     Where           
         t.ClientContactInfoId =0;
		 
-- Assign row numbers to match old ClientContactInfoId with new ClientContactInfoId           ;
             
     WITH TempRows AS (               
     SELECT ClientContactInfoId, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNum FROM #tmp_ClientContactInfo WHERE ClientContactInfoId = 0           ),        
     NewRows AS (SELECT NewContactInfoId, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNum FROM @NewContactInfoIds           )          
     UPDATE 
     t SET t.ClientContactInfoId = n.NewContactInfoId  FROM TempRows t JOIN NewRows n ON
     t.RowNum = n.RowNum;

	 --Maintain logs for insert 
	 --Select * from #tmp_ClientContactInfo
			    
--ConatctInfo  Logs           		
          
              -- Concatenate ContactInfoIds values from the [pat].[ClientContactInfo] table
              SELECT @ContactInfoIds = STUFF(
              (SELECT ',' + CAST(ClientContactInfoId AS NVARCHAR(MAX))
               FROM #tmp_ClientContactInfo
               WHERE ClientContactInfoId != 0
               FOR XML PATH('')), 1, 1, '');
          
          ---- Output the concatenated ContactInfoIds
          --SELECT @ContactInfoIds;
	
	
           BEGIN TRY
           Exec dbo.usp_adm_SaveAuditLogFromTableLog 
       		@tablename='[pat].[ClientContactInfo]',
       		@tablenamelog='[pat].[ClientContactInfoLog]',
       		@Screen=@ScreenName,
       		@uniquekey='ClientContactInfoId',
       		@Ids=@ContactInfoIds, --it is dynamic ids params '5,28'
       		@isClient=1,
       		@Action='U' --it is action 
       END TRY
       BEGIN CATCH
       END CATCH 

	END
	--Update 
	ELSE
	BEGIN

	---Maintain ContactInfo Address Logs  
         Insert into  [pat].[ClientContactInfoLog]      
                (      
                [ClientContactInfoId],ClientId, ContactTypeId , SecondaryContactTypeId ,     
                Phone, SecondaryPhone , PreferenceId , PrimaryEmail , SecondaryEmail , AppointmentRemindersId,            
                [CreatedBy] , [CreatedOn] , [CreatedIpAddress], [LastModifiedBy] , [LastModifiedOn] , [LastModifiedIpAddress] ,      
                [IsActive]  , [IsDeleted]  , [DeletedBy]  , [DeletedOn] , [DeletedIpAddress] ,      
                [VersionId] , [Guid]         
                )      
                Select       
                agd.[ClientContactInfoId], agd.ClientId, agd.ContactTypeId, agd.SecondaryContactTypeId, agd.Phone,   
    agd.SecondaryPhone, agd.PreferenceId,agd.PrimaryEmail, agd.SecondaryEmail, agd.AppointmentRemindersId,  
                agd.[CreatedBy] , agd.[CreatedOn] , agd.[CreatedIpAddress], agd.[LastModifiedBy] , agd.[LastModifiedOn] , agd.[LastModifiedIpAddress] ,      
                agd.[IsActive]  , agd.[IsDeleted]  , agd.[DeletedBy]  , agd.[DeletedOn] , agd.[DeletedIpAddress]  ,      
                agd.[VersionId] , agd.[Guid]       
                      
                FROM          
                    [pat].ClientContactInfo agd     
                JOIN          
                    #tmp_ClientContactInfo t          
                ON          
                    agd.ClientContactInfoId = t.ClientContactInfoId           
                    --AND agd.ClientId = @ClientId          
                WHERE          
                   t.ClientContactInfoId != 0;
				  

	UPDATE pa          
                  SET        
                      pa.ContactTypeId=t.ContactTypeId,           
                      pa.SecondaryContactTypeId=t.SecondaryContactTypeId, 
					  pa.Phone = CASE WHEN [dbo].[udf_DecryptText](Guid, pa.Phone) = t.Phone THEN pa.Phone ELSE[dbo].[udf_EncryptText](Guid, t.Phone)  END,
					  pa.SecondaryPhone = CASE WHEN [dbo].[udf_DecryptText](Guid, pa.SecondaryPhone) = t.SecondaryPhone THEN pa.SecondaryPhone ELSE[dbo].[udf_EncryptText](Guid, t.SecondaryPhone)  END,
					  pa.PrimaryEmail = CASE WHEN [dbo].[udf_DecryptText](Guid, pa.PrimaryEmail) = t.PrimaryEmail THEN pa.PrimaryEmail ELSE[dbo].[udf_EncryptText](Guid, t.PrimaryEmail)  END,
					  pa.SecondaryEmail = CASE WHEN [dbo].[udf_DecryptText](Guid, pa.SecondaryEmail) = t.SecondaryEmail THEN pa.SecondaryEmail ELSE[dbo].[udf_EncryptText](Guid, t.SecondaryEmail)  END,
					  pa.PreferenceId=t.PreferenceId,                                                        
                      pa.AppointmentRemindersId=t.AppointmentRemindersId,           
                      pa.LastModifiedBy = @userid,          
                      pa.LastModifiedOn = @currentdate,          
                      pa.LastModifiedIpAddress = @IpAddress,          
                      pa.IsActive = t.IsActive,          
                      pa.IsDeleted = t.IsDeleted,          
                      pa.VersionId=pa.VersionId+1     
         ---- Conditional update for deletion information          
         --             pa.DeletedBy = CASE WHEN t.IsDeleted = 1 THEN @userid ELSE null END,          
         --             pa.DeletedOn = CASE WHEN t.IsDeleted = 1 THEN @currentdate ELSE null END,          
         --             pa.DeletedIpAddress = CASE WHEN t.IsDeleted = 1 THEN @IpAddress ELSE null END      
                  FROM          
                      pat.ClientContactInfo  pa          
                  JOIN          
                      #tmp_ClientContactInfo t          
                  ON          
                      pa.ClientContactInfoId = t.ClientContactInfoId and pa.ClientId=@ClientId          
               Where           
                  t.ClientContactInfoId!=0;				 				

		--ConatctInfo  Logs           		
           
              -- Concatenate ContactInfoIds values from the [pat].[ClientContactInfo] table
              SELECT @ContactInfoIds = STUFF(
              (SELECT ',' + CAST(ClientContactInfoId AS NVARCHAR(MAX))
               FROM #tmp_ClientContactInfo
               WHERE ClientContactInfoId != 0
               FOR XML PATH('')), 1, 1, '');
          
          ---- Output the concatenated ContactInfoIds
          --SELECT @ContactInfoIds;
	
	
           BEGIN TRY
          Exec dbo.usp_adm_SaveAuditLogFromTableLog 
       		@tablename='[pat].[ClientContactInfo]',
       		@tablenamelog='[pat].[ClientContactInfoLog]',
       		@Screen=@ScreenName,
       		@uniquekey='ClientContactInfoId',
       		@Ids=@ContactInfoIds, --it is dynamic ids params '5,28'
       		@isClient=1,
       		@Action='U' --it is action 
       END TRY
       BEGIN CATCH
       END CATCH 

	END--ELSE END
    
        
      	  
         
    
       
   
  
  
     
	 --Update User table for Mobile Number
	 Declare @User_ID int,@Mobile Nvarchar(100);
     
	 Select top 1 @Mobile=[dbo].[udf_DecryptText](Guid, Phone) from [pat].ClientContactInfo where ClientId=@ClientId
           
         
     SELECT @User_ID=UserId                               
     FROM pat.ClientInfo           
     WHERE ClientId = @ClientId  
      
	   UPDATE org.[User]
         SET            
             MobileNo =  @Mobile ,
			 LastModifiedBy = @userid,
             LastModifiedOn = @currentdate,                      
             LastModifiedIpAddress = @IpAddress
         WHERE 
             UserId = @User_ID; 
  
  
          SELECT 200 AS Status, ' Address Details Saved successfully.' AS [Message], '' AS ErrorDetail;    
          COMMIT TRANSACTION;   
            
    END TRY    
    BEGIN CATCH    
        SET @ErrorMessage = ERROR_MESSAGE();    
        SET @ErrorTable = ERROR_PROCEDURE();    
   ROLLBACK TRANSACTION;  
        SELECT 500 AS Status, CONCAT('An error occurred in the ', @ErrorTable, ' table: ', @ErrorMessage) AS [Message],'' AS ErrorDetail;;    
    END CATCH    
END