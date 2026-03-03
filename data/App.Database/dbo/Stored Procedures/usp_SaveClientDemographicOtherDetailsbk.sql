
--[dbo].[usp_SaveClientDemographicOtherDetails]        55

create              PROCEDURE [dbo].[usp_SaveClientDemographicOtherDetailsbk]          
 @userId int,          
 @IpAddress varchar(200),          
 @UserName varchar(200),          
 @xml_GuardianDetails XML = '',          
 @xml_PracticeAssignment XML='',          
 @xml_ReferralSource XML=''          
          
AS          
BEGIN          
          
set nocount on            
DECLARE @currentdate datetime2=getutcdate();            
DECLARE @guid uniqueidentifier ;           
Declare @ClientId int;          
          
BEGIN TRY     
  BEGIN TRANSACTION  
           SELECT TOP 1 @ClientId=ClientId,@guid=Guid               
    from pat.ClientInfo                
    WHERE ([dbo].[udf_DecryptText](Guid, UserName) = @UserName)                           
          AND IsDeleted = 0            
          
             --Guardian Details          
          
   DROP TABLE IF EXISTS #tmp_GuardianDetails;          
          
         CREATE TABLE #tmp_GuardianDetails          
         (          
            GuardianId int,[ClientId] int, [FirstName] nvarchar(100), [MiddleInitail] nvarchar(MAX),          
            [LastName] nvarchar(MAX), [Suffix] int, [DOB] nvarchar(MAX), [RelationshipId] int,          
            [Phones] nvarchar(MAX), [Email] nvarchar (MAX)          
      ,IsActive bit ,IsDeleted bit           
         );          
          
     INSERT INTO #tmp_GuardianDetails          
      (          
         GuardianId,[ClientId], [FirstName], [MiddleInitail], [LastName], [Suffix],          
         [DOB], [RelationshipId], [Phones], [Email]          
      ,IsActive,IsDeleted          
      )          
      SELECT    REPLACE(t.n.value('GuardianId[1]', 'int'), '''', '') AS GuardianId          
           , REPLACE(t.n.value('ClientId[1]', 'nvarchar(MAX)'), '''', '') AS [ClientId]          
        , REPLACE(t.n.value('FirstName[1]', 'nvarchar(MAX)'), '''', '') AS [FirstName]          
        , REPLACE(t.n.value('MiddleInitail[1]', 'nvarchar(MAX)'), '''', '') AS [MiddleInitail]          
        , REPLACE(t.n.value('LastName[1]', 'nvarchar(MAX)'), '''', '') AS [LastName]          
        , REPLACE(t.n.value('Suffix[1]', 'nvarchar(MAX)'), '''', '') AS [Suffix]          
        , REPLACE(t.n.value('DOB[1]', 'nvarchar(MAX)'), '''', '') AS [DOB]          
        , REPLACE(t.n.value('RelationshipId[1]', 'nvarchar(MAX)'), '''', '') AS [RelationshipId]          
     , REPLACE(t.n.value('Phones[1]', 'nvarchar(MAX)'), '''', '') AS [Phones]          
     , REPLACE(t.n.value('Email[1]', 'nvarchar(MAX)'), '''', '') AS [Email]          
     , REPLACE(t.n.value('IsActive[1]', 'bit'), '''', '') AS [IsActive]          
     , REPLACE(t.n.value('IsDeleted[1]', 'bit'), '''', '') AS [IsDeleted]          
      FROM @xml_GuardianDetails.nodes('/ArrayOfGuardianDetailsDto/GuardianDetailsDto') as t(n);          
      
 -- Temporary table to store the mapping of Old to New GuardianId        
     DECLARE @NewGuardianIds TABLE (OldGuardianId INT, NewGuardianId INT);  
       
	--this is used to update active and delete value based on clientId and guardianid which is not present in xml
				   
           UPDATE agd          
                SET 
				    agd.LastModifiedBy = @userid,              
                    agd.LastModifiedOn = @currentdate,              
                    agd.LastModifiedIpAddress = @IpAddress,   
                    agd.VersionId=agd.VersionId+1,  
					agd.IsActive = 0,      
					agd.IsDeleted=1,
                    agd.DeletedBy = @userid,          
                    agd.DeletedOn =  @currentdate ,          
                    agd.DeletedIpAddress =  @IpAddress          
                 FROM [pat].[GuardianDetails] agd
                 LEFT JOIN #tmp_GuardianDetails t
                     ON agd.GuardianId = t.GuardianId
                 WHERE agd.ClientId = @ClientId
                   AND t.GuardianId IS NULL
                ;
				  









     INSERT INTO [pat].[GuardianDetails]        
        (          
               ClientId, FirstName, MiddleInitail, LastName, Suffix,          
                DOB, RelationshipId, Phones, Email,          
                CreatedBy, CreatedOn, CreatedIpAddress,          
                IsActive, IsDeleted, VersionId,Guid          
        )   
   OUTPUT INSERTED.GuardianId INTO @NewGuardianIds(NewGuardianId)  
        SELECT  @ClientId          
          , [dbo].[udf_EncryptText](@guid, t.[FirstName])          
          , [dbo].[udf_EncryptText](@guid, t.[MiddleInitail])          
          , [dbo].[udf_EncryptText](@guid, t.[LastName])          
          , t.[Suffix]          
          , [dbo].[udf_EncryptText](@guid, t.[DOB])          
          , t.[RelationshipId]          
     , [dbo].[udf_EncryptText](@guid, t.[Phones])          
     , [dbo].[udf_EncryptText](@guid, t.[Email])          
          , @userId          
          , @currentdate          
          , @IpAddress [CreatedIpAddress]          
          , 1 [IsActive]          
          , 0 [IsDeleted]          
     , 1 [VersionId]          
     , @guid          
        FROM #tmp_GuardianDetails t          
     WHERE          
                t.GuardianId = 0;    
         
		 -- Assign row numbers to match old GuardianIds with new GuardianIds           ;
             
             WITH TempRows AS (               
             SELECT GuardianId, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNum FROM #tmp_GuardianDetails WHERE GuardianId = 0           ),        
             NewRows AS (SELECT NewGuardianId, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS RowNum FROM @NewGuardianIds           )          
             UPDATE 
             t SET t.GuardianId = n.NewGuardianId  FROM TempRows t JOIN NewRows n ON
             t.RowNum = n.RowNum;  
            
    --      -- Check if any records were inserted               
		  
		  --SELECT * FROM #tmp_GuardianDetails     
		  

		         --Maintain logs    
       
        Insert into  [pat].[GuardianDetailLogs]      
        (      
        [GuardianId] , [ClientId], [LastName] , [FirstName] ,[MiddleInitail] ,      
        [Suffix] , [DOB] , [RelationshipId] , [Phones] , [Email] ,      
        [CreatedBy] , [CreatedOn] , [CreatedIpAddress], [LastModifiedBy] , [LastModifiedOn] , [LastModifiedIpAddress] ,      
        [IsActive]  , [IsDeleted]  , [DeletedBy]  , [DeletedOn] , [DeletedIpAddress] , [Address] ,      
        [AptOrUnit] , [City]  , [SecondaryPhone] , [StateId] , [ZipCode] , [VersionId] , [Guid]         
        )      
        Select       
        agd.[GuardianId] , agd.[ClientId], agd.[LastName] , agd.[FirstName] ,agd.[MiddleInitail] ,      
        agd.[Suffix] , agd.[DOB] ,agd. [RelationshipId] , agd.[Phones] , agd.[Email] ,      
        agd.[CreatedBy] , agd.[CreatedOn] , agd.[CreatedIpAddress], agd.[LastModifiedBy] , agd.[LastModifiedOn] , agd.[LastModifiedIpAddress] ,      
        agd.[IsActive]  , agd.[IsDeleted]  , agd.[DeletedBy]  , agd.[DeletedOn] , agd.[DeletedIpAddress] , agd.[Address] ,      
        agd.[AptOrUnit] , agd.[City]  , agd.[SecondaryPhone] , agd.[StateId] , agd.[ZipCode] , agd.[VersionId] , agd.[Guid]       
              
     FROM          
  [pat].[GuardianDetails] agd        
        JOIN          
                    #tmp_GuardianDetails t          
                ON          
                    agd.GuardianId = t.GuardianId           
                    AND agd.ClientId = @ClientId          
                WHERE          
                   t.GuardianId != 0; 


         
    UPDATE agd          
                SET     
        agd.ClientId=@ClientId,  
                    agd.FirstName = [dbo].[udf_EncryptText](@guid, t.[FirstName]),          
                    agd.MiddleInitail = [dbo].[udf_EncryptText](@guid, t.[MiddleInitail]),          
                    agd.LastName = [dbo].[udf_EncryptText](@guid, t.[LastName]),          
                    agd.Suffix = t.Suffix,          
                    agd.DOB = [dbo].[udf_EncryptText](@guid, t.[DOB]),          
                    agd.RelationshipId = t.RelationshipId,          
                    agd.Phones = [dbo].[udf_EncryptText](@guid, t.[Phones]),          
                    agd.Email = [dbo].[udf_EncryptText](@guid, t.[Email]),          
                    agd.LastModifiedBy = @userid,          
                    agd.LastModifiedOn = @currentdate,          
                    agd.LastModifiedIpAddress = @IpAddress,          
                    agd.IsActive = t.IsActive,          
                    agd.IsDeleted = t.IsDeleted,          
                    agd.VersionId=agd.VersionId+1         
                     
                 FROM          
                    [pat].[GuardianDetails] agd          
                JOIN          
                    #tmp_GuardianDetails t          
                ON          
                    agd.GuardianId = t.GuardianId           
                           
                WHERE          
                   t.GuardianId != 0 ;       
				   

	Select a.versionid,isnull(b.versionid,0),isnull(b.FirstName,space(0)),isnull(a.FirstName,space(0))   from  [pat].[GuardianDetails] a 
left join [pat].[GuardianDetailLogs]  b on a.GuardianId=b.GuardianId  and a.versionid=isnull(b.versionid,0)+1
where a.GuardianId in(5,29)  
and isnull(b.FirstName,space(0))<>isnull(a.FirstName,space(0))  
and a.versionid=isnull(b.versionid,0)+1
			
				    
  
         
      
         --Guardian Demographic Logs 
          		
				DECLARE @GuardianIds NVARCHAR(MAX);
          
          -- Concatenate GuardianId values from the [pat].[GuardianDetails] table
          SELECT @GuardianIds = STUFF(
              (SELECT ',' + CAST(GuardianId AS NVARCHAR(MAX))
               FROM #tmp_GuardianDetails
               WHERE GuardianId != 0
               FOR XML PATH('')), 1, 1, '');
          
          ---- Output the concatenated GuardianIds
          --SELECT @GuardianIds;
	print @GuardianIds
	
                  BEGIN TRY
           Exec dbo.usp_adm_SaveAuditLogFromTableLog 
       		@tablename='[pat].[GuardianDetails]',
       		@tablenamelog='[pat].[GuardianDetailLogs]',
       		@Screen='Client Demographic',
       		@uniquekey='GuardianId',
       		@Ids=@GuardianIds, --it is dynamic ids 
       		@isClient=1,
       		@Action='U' --it is action 
       END TRY
       BEGIN CATCH
       END CATCH         
       
   --Referral Source and Practice Assignment in not needed now can be use in future       
      
      
      
   --        --ReferralSurce Details          
      DROP TABLE IF EXISTS #tmp_ReferralSource;          
          
         CREATE TABLE #tmp_ReferralSource          
         (          
            ReferralId int, [ClientId] int, ReferralSourceId int, ReferralFullName varchar(50),          
            Address varchar(200), Organization varchar(50),ReferralPhone varchar(50),ReferralEmail varchar(50)                     
         );          
          
   INSERT INTO #tmp_ReferralSource          
      (          
         ReferralId , ReferralSourceId , ReferralFullName ,          
            Address , Organization ,ReferralPhone ,ReferralEmail            
      )          
       SELECT    REPLACE(t.n.value('ReferralId[1]', 'int'), '''', '') AS [ReferralId]          
           --, REPLACE(t.n.value('ClientId[1]', 'int'), '''', '') AS [ClientId]          
        , REPLACE(t.n.value('ReferralSourceId[1]', 'int'), '''', '') AS ReferralSourceId          
        , REPLACE(t.n.value('ReferralFullName[1]', 'varchar(50)'), '''', '') AS ReferralFullName          
        , REPLACE(t.n.value('Address[1]', 'varchar(200)'), '''', '') AS Address          
        , REPLACE(t.n.value('Organization[1]', 'varchar(50)'), '''', '') AS Organization           
     , REPLACE(t.n.value('ReferralPhone[1]', 'varchar(50)'), '''', '') AS ReferralPhone           
     , REPLACE(t.n.value('ReferralEmail[1]', 'varchar(50)'), '''', '') AS ReferralEmail           
      FROM @xml_ReferralSource.nodes('/ArrayOfReferralSourceDto/ReferralSourceDto') as t(n);          
          
      INSERT INTO [pat].[ReferralSource]            
        (          
         [ClientId] , ReferralSourceId , ReferralFullName ,          
          Address , Organization ,ReferralPhone ,ReferralEmail   ,          
                CreatedBy, CreatedOn, CreatedIpAddress,          
                IsActive, IsDeleted,VersionId,Guid          
        )          
        SELECT  @ClientId          
          , t.ReferralSourceId          
          , [dbo].[udf_EncryptText](@guid, t.ReferralFullName)                   
          , [dbo].[udf_EncryptText](@guid, t.Address)          
     , [dbo].[udf_EncryptText](@guid, t.Organization)           
     , [dbo].[udf_EncryptText](@guid, t.ReferralPhone)          
     , [dbo].[udf_EncryptText](@guid, t.ReferralEmail)              
          , @userid          
          , @currentdate          
          , @IpAddress [CreatedIpAddress]          
          , 1 [IsActive]          
          , 0 [IsDeleted]          
     , 1 [VersionId]          
     ,@guid          
        FROM #tmp_ReferralSource t          
      Where     
      t.Referralid = 0;          
          
          
           UPDATE rf          
                  SET          
                      rf.ReferralSourceId=t.ReferralSourceId,           
                      rf.ReferralFullName = [dbo].[udf_EncryptText](@guid, t.ReferralFullName),          
                      rf.Address = [dbo].[udf_EncryptText](@guid, t.Address),          
                      rf.Organization = [dbo].[udf_EncryptText](@guid, t.Organization),                                
                      rf.ReferralPhone = [dbo].[udf_EncryptText](@guid, t.ReferralPhone),                                
                      rf.ReferralEmail = [dbo].[udf_EncryptText](@guid, t.ReferralEmail),          
                      rf.LastModifiedBy = @userid,          
                      rf.LastModifiedOn = @currentdate,          
                      rf.LastModifiedIpAddress = @IpAddress,          
                      rf.IsActive = 1,          
                      rf.IsDeleted = 0,          
                      rf.VersionId=rf.VersionId+1          
                  FROM          
                      [pat].[ReferralSource]   rf          
                  JOIN          
                      #tmp_ReferralSource t          
                  ON          
                      rf.ReferralId = t.ReferralId and rf.ClientId=@ClientId          
                  Where           
                   t.Referralid!=0;          
          
      --Practice Assignment Details          
              
      DROP TABLE IF EXISTS #tmp_PracticeAssignment;          
          
         CREATE TABLE #tmp_PracticeAssignment          
         (          
            PracticeAssignmentId int, [ClientId] int, PrescribingClinicianId int, TherapistId int,          
            PrimaryLocationId int, PrimaryDiagnosis varchar(100)                      
         );          
          
   INSERT INTO #tmp_PracticeAssignment          
      (          
         PracticeAssignmentId , PrescribingClinicianId , TherapistId ,          
            PrimaryLocationId , PrimaryDiagnosis           
      )          
      SELECT  REPLACE(t.n.value('PracticeAssignmentId[1]', 'int'), '''', '') AS PracticeAssignmentId           
           --, REPLACE(t.n.value('ClientId[1]', 'int'), '''', '') AS [ClientId]          
        , REPLACE(t.n.value('PrescribingClinicianId[1]', 'int'), '''', '') AS PrescribingClinicianId          
        , REPLACE(t.n.value('TherapistId[1]', 'int'), '''', '') AS TherapistId          
        , REPLACE(t.n.value('PrimaryLocationId[1]', 'int'), '''', '') AS PrimaryLocationId          
        , REPLACE(t.n.value('PrimaryDiagnosis[1]', 'varchar(100)'), '''', '') AS PrimaryDiagnosis                  
      FROM @xml_PracticeAssignment.nodes('/ArrayOfPracticeAssignmentDto/PracticeAssignmentDto') as t(n);          
          
          
   INSERT INTO [pat].[PracticeAssignment]      
        (          
         ClientId, PrescribingClinicianId , TherapistId ,          
          PrimaryLocationId , PrimaryDiagnosis ,          
                CreatedBy, CreatedOn, CreatedIpAddress,          
                IsActive, IsDeleted,VersionId, Guid          
        )          
        SELECT  @ClientId          
          , t.PrescribingClinicianId          
          , t.TherapistId          
          , t.PrimaryLocationId          
          , t.PrimaryDiagnosis                   
          , @userid          
          , @currentdate          
          , @IpAddress [CreatedIpAddress]          
          , 1 [IsActive]          
          , 0 [IsDeleted]          
     , 1 [VersionId]          
     , @guid          
        FROM #tmp_PracticeAssignment t          
     Where           
         t.PracticeAssignmentId =0;;          
          
   UPDATE pa          
                  SET        
          pa.PrescribingClinicianId=t.PrescribingClinicianId,           
                      pa.TherapistId=t.TherapistId,           
       pa.PrimaryLocationId=t.PrimaryLocationId,              
       pa.PrimaryDiagnosis=t.PrimaryDiagnosis,           
                      pa.LastModifiedBy = @userid,          
                      pa.LastModifiedOn = @currentdate,          
                      pa.LastModifiedIpAddress = @IpAddress,          
                      pa.IsActive = 1,          
                      pa.IsDeleted = 0,          
       pa.VersionId=pa.VersionId+1          
                  FROM          
                      [pat].[PracticeAssignment] pa          
                  JOIN          
                      #tmp_PracticeAssignment t          
                  ON          
                      pa.PracticeAssignmentId = t.PracticeAssignmentId and pa.ClientId=@ClientId          
    Where           
         t.PracticeAssignmentId!=0;          
      -- select 1/0   
           SELECT 200 AS Status, 'Client Details saved successfully.' AS [Message], '' AS ErrorDetail;           
  COMMIT TRANSACTION;   
  
END TRY          
          
BEGIN CATCH          
-- Handle the error and return a message          
        DECLARE @ErrorMessage NVARCHAR(4000);          
        DECLARE @ErrorSeverity INT;          
        DECLARE @ErrorState INT;          
  Declare @StatusMessage Nvarchar(Max);           
        SELECT           
            @ErrorMessage = ERROR_MESSAGE(),          
            @ErrorSeverity = ERROR_SEVERITY(),          
            @ErrorState = ERROR_STATE();          
        ROLLBACK TRANSACTION;  
        SET @StatusMessage = 'Error occurred: ' + @ErrorMessage;          
           SELECT 400 AS Status, @StatusMessage AS [Message], '' AS ErrorDetail;           
          
END CATCH          
END