
--org_GetAuditLogs 1,1,50,'auditlogsid','desc'
--[dbo].[usp_UpdateNewVisitFlags] 1,'::91',1,true,false
--Use [CatalystBehvOrganization]
CREATE   PROCEDURE [dbo].[usp_UpdateNewVisitFlags]
    @userid int,  
    @IpAddress nvarchar(max)=null,
    @OrganizationId INT,
    @NewVisitTherapist BIT,
    @NewVisitSpecialist BIT  
AS
BEGIN
 
DECLARE @ErrorMessage NVARCHAR(4000);    
DECLARE @ErrorTable NVARCHAR(100);
DECLARE	
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='';

BEGIN TRY   
    -- Begin a transaction
    BEGIN TRANSACTION;
    
	set @oldvalues=
		(
		select ProcedureAppointmentId,NewVisitTherapist,NewVisitSpecialist from org.[Procedure] WHERE OrganizationId = @OrganizationId 		
          AND IsDeleted = 0
		  FOR JSON PATH, INCLUDE_NULL_VALUES  
		)
    Select @oldvalues
    IF @NewVisitTherapist = 1
    BEGIN
        UPDATE org.[Procedure]
        SET NewVisitTherapist = 0,
            LastModifiedOn = GETDATE(),
            LastModifiedBy = @OrganizationId
        WHERE OrganizationId = @OrganizationId
		AND NewVisitTherapist = 1
          AND IsDeleted = 0;
    END

    
    IF @NewVisitSpecialist = 1
    BEGIN
        UPDATE org.[Procedure]
        SET NewVisitSpecialist = 0,
            LastModifiedOn = GETDATE(),
            LastModifiedBy = @OrganizationId
        WHERE OrganizationId = @OrganizationId
		AND NewVisitSpecialist = 1
          AND IsDeleted = 0;
    END


	INSERT INTO [org].[ProcedureLog] 
	(
    ProcedureAppointmentId,ProcedureId,CPTCode,Description,ServiceUnit,
	Fee,PlaceOfServiceId,DefaultApptDurationId,
    ColorAssignedId,BillInsurance,AddOnCharge,AllowableVisit,PatientReminder,DefaultAsNextAppt,
    TelehealthService,LaboratoryService,Inactive,
	CreatedBy,CreatedOn,CreatedIpAddress,LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,
    IsActive,IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,
	ProgressNoteTypeId,Modifier,OrganizationId,NewVisitSpecialist,NewVisitTherapist,IsCancelNote
    ) 
	SELECT
	ProcedureAppointmentId,ProcedureId,CPTCode,Description,ServiceUnit,
	Fee,PlaceOfServiceId,DefaultApptDurationId,
    ColorAssignedId,BillInsurance,AddOnCharge,AllowableVisit,PatientReminder,DefaultAsNextAppt,
    TelehealthService,LaboratoryService,Inactive,
	CreatedBy,CreatedOn,CreatedIpAddress,LastModifiedBy,LastModifiedOn,LastModifiedIpAddress,
    IsActive,IsDeleted,DeletedBy,DeletedOn,DeletedIpAddress,
	ProgressNoteTypeId,Modifier,OrganizationId,NewVisitSpecialist,NewVisitTherapist,IsCancelNote	                             
   FROM         
       org.[Procedure]   
   WHERE         
        OrganizationId = @OrganizationId  AND IsDeleted = 0




	--Maintain Logs
	set @newvalues=
	   (
	  select ProcedureAppointmentId,NewVisitTherapist,NewVisitSpecialist from org.[Procedure] WHERE OrganizationId = @OrganizationId 		
          AND IsDeleted = 0 
		  FOR JSON PATH, INCLUDE_NULL_VALUES  
	   )
  select @newvalues
	   Begin Try
	   Exec dbo.usp_adm_SaveAuditLogFromTable @tablename ='[org].[Procedure]',
	   @Screen ='add-update-procedure',
	   @oldvalues = @oldvalues,
	   @newvalues =@newvalues ,
	   @uniquekey ='ProcedureAppointmentId',
	   @UserId =@UserId,
	   @IpAddress=@IpAddress;
	   End Try
	   Begin Catch		
	   End Catch;

	   SELECT 200   Status, 'Updated Successfully' AS [Message], '' AS ErrorDetail; 
    -- Commit the transaction if successful
    COMMIT TRANSACTION
End Try
	BEGIN CATCH    
        SET @ErrorMessage = ERROR_MESSAGE();    
        SET @ErrorTable = ERROR_PROCEDURE();    
       
	   ROLLBACK TRANSACTION;  
       
	   SELECT 500 AS Status, CONCAT('An error occurred in the ', @ErrorTable, ' table: ', @ErrorMessage) AS [Message],'' AS ErrorDetail;;    
    END CATCH  
END