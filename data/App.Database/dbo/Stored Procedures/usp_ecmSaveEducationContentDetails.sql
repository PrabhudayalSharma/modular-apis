Create   procedure dbo.usp_ecmSaveEducationContentDetails
@EContentId int =0,
@Title varchar(500),
@CategoryIds varchar(1000) ,
@Content text =null,
@AttachedFileUrl varchar(200)  = null,
@IsCommon bit =null,
@AssignedToRoles varchar(1000) =null,
@UserId int=1,
@IpAddress NVARCHAR(200)='',
@OrganizationId int,
@IsActive bit=1,
@Action varchar(1)='A'
as
BEGIN
SET NOCOUNT ON   
DECLARE @CurrentDate datetime2=getutcdate(); 

DECLARE @tablename varchar(200)='EducationContents',
@Screen varchar(200)='EducationContents',
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='',
@uniquekey NVARCHAR(200)='EContentId';

BEGIN TRY
BEGIN TRANSACTION;
BEGIN

DECLARE @tempCategory table
(
CategoryId int,
EContentId int
)

insert into @tempCategory
select value,@EContentId from string_split(@CategoryIds,',');


DECLARE @tempContentRole table
(
AgencyRoleId int,
EContentId int
)

insert into @tempContentRole
select value,@EContentId from string_split(@AssignedToRoles,',');


if @Action='A'
BEGIN

	IF NOT EXISTS(SELECT  TOP 1 ec.EContentId FROM [org].EducationContents ec  
	        INNER JOIN [org].EducationContentCategory ecc
			on ec.EContentId=ecc.EContentId 
			INNER JOIN @tempCategory tc on tc.CategoryId=ecc.CategoryId
			WHERE ec.Title=@Title and isdeleted=0
	)
	BEGIN
	     INSERT INTO [org].EducationContents
		 (Title,Content,AttachedFileUrl,
          IsCommon,OrganizationId,CreatedBy,CreatedOn,CreatedIpAddress,
		  IsActive,IsDeleted)
		  SELECT @Title,@Content,@AttachedFileUrl,
          @IsCommon,@OrganizationId,@UserId,@CurrentDate,@IpAddress,
		  1,0;

		  SET @EContentId=scope_identity();

		SET @oldvalues='[]'
		SET @newvalues=
		(
		SELECT * from [org].EducationContents WHERE EContentId=@EContentId	
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
		BEGIN Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		END Try
		BEGIN Catch		
		END Catch;  

		  INSERT INTO [org].EducationContentCategory
		  (EContentId,CategoryId)
		  select @EContentId, CategoryId from @tempCategory;

		  
		  INSERT INTO [org].EducationContentRole
		  (EContentId,AgencyRoleId)
		  select @EContentId, AgencyRoleId from @tempContentRole;

		  SELECT cast(1 as bit) IsSuccess, 'Education Content Details saved successfully.' AS [Message], '' AS ErrorDetail,@EContentId As Data;           
      

	END
	ELSE
	 SELECT cast(0 as bit) IsSuccess, 'Education Content Details already exists.' AS [Message], '' AS ErrorDetail,0 As Data;           
      

END
ELSE if @Action='U'
BEGIN


    IF NOT EXISTS(SELECT  TOP 1 ec.EContentId FROM [org].EducationContents ec  
	        INNER JOIN [org].EducationContentCategory ecc
			on ec.EContentId=ecc.EContentId 
			INNER JOIN @tempCategory tc on tc.CategoryId=ecc.CategoryId
		  and tc.EContentId=ecc.EContentId
			WHERE ec.Title=@Title and isdeleted=0 and ec.EContentId<>@EContentId
	)
	BEGIN

	 SET @oldvalues=
		(
		SELECT * from [org].EducationContents WHERE EContentId=@EContentId	
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);

	   UPDATE [org].EducationContents
	   SET
	    Title=@Title,
		Content=@Content,
		AttachedFileUrl=@AttachedFileUrl,
		IsCommon=@IsCommon,
		LastModifiedBy=@UserId,
        LastModifiedOn=@CurrentDate,
        LastModifiedIpAddress=@IpAddress,
		isActive=@IsActive
	  WHERE EContentId=@EContentId;

		SET @newvalues=
		(
		SELECT * from [org].EducationContents WHERE EContentId=@EContentId	
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
		BEGIN Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;

			
		END Try
		BEGIN Catch		
	END Catch;  

	  INSERT INTO [org].EducationContentCategory
		  (EContentId,CategoryId)
	  SELECT @EContentId, t.CategoryId from @tempCategory t
	  LEFT JOIN [org].EducationContentCategory  ecc
	  on t.CategoryId=ecc.CategoryId and t.EContentId=ecc.EContentId
	  where ecc.CategoryId Is Null;

	  Delete ecc from @tempCategory t
	  right JOIN [org].EducationContentCategory  ecc
	  on t.CategoryId=ecc.CategoryId and t.EContentId=ecc.EContentId
	  where t.CategoryId Is Null and ecc.EContentId=@EContentId;;

		  
	  INSERT INTO [org].EducationContentRole
	  (EContentId,AgencyRoleId)
	  SELECT @EContentId, t.AgencyRoleId from @tempContentRole t
	  LEFT JOIN [org].EducationContentRole  ecc
	  on t.AgencyRoleId=ecc.AgencyRoleId and t.EContentId=ecc.EContentId
	  where ecc.AgencyRoleId Is Null;


	  Delete ecr from @tempContentRole t
	  right JOIN [org].EducationContentRole  ecr
	  on t.AgencyRoleId=ecr.AgencyRoleId and t.EContentId=ecr.EContentId
	  where t.AgencyRoleId Is Null and ecr.EContentId=@EContentId;

	 SELECT cast(1 as bit) IsSuccess, 'Education Content Details updated successfully.' AS [Message], '' AS ErrorDetail,@EContentId As Data;           
      
	END
	ELSE
		SELECT cast(0 as bit) IsSuccess, 'Education Content Details already exists.' AS [Message], '' AS ErrorDetail,@EContentId As Data;           
    

END
ELSE if @Action='D'
BEGIN

   if NOT EXISTS(SELECT top 1 EContentId from  [org].EducationContents WHERE EContentId=@EContentId and IsDeleted=1)
   BEGIN
     SET @oldvalues=
		(
		SELECT * from [org].EducationContents WHERE EContentId=@EContentId	
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);


     UPDATE [org].EducationContents
	   SET
	    IsActive=0,
		IsDeleted=1,
		DeletedBy=@UserId,
        DeletedOn=@CurrentDate,
       DeletedIpAddress=@IpAddress
	  WHERE EContentId=@EContentId;

	  SET @newvalues=
		(
		SELECT * from [org].EducationContents WHERE EContentId=@EContentId	
		FOR JSON PATH, INCLUDE_NULL_VALUES  
		);
		BEGIN Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		END Try
		BEGIN Catch		
		END Catch;  

	   SELECT cast(1 as bit) IsSuccess, 'Education Content Details deleted successfully.' AS [Message], '' AS ErrorDetail,@EContentId As Data;           
      
   END
   ELSE
       SELECT cast(0 as bit) IsSuccess, 'Education Content Details already deleted.' AS [Message], '' AS ErrorDetail,@EContentId As Data;           
 

END

 COMMIT TRANSACTION
END
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION
      drop table if exists #tempAvailabilty;
		--set @success=0
	  SELECT 500 AS STATUS
			, 'Something went wrong. Request cannot be processed.' AS [Message]
			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess
	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
	 source,created_datetime,created_by)
	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
	 ERROR_PROCEDURE(),@CurrentDate,@UserId;
END CATCH
END