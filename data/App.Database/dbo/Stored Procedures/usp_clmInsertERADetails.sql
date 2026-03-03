-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[usp_clmInsertERADetails] 
    @jsonData NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
 
    -- Step 1: Insert into PaymentDetails table
    INSERT INTO [clm].[PaymentDetails] (PaidDate, PayerState, PayerCompanyId, PayerAddr1, ProvRouting, PayerRouting, PayerCity, EraId, PaymentFormat, PayerName, PaidAmount, ProvAccount, PayerAccount, PaymentMethod, PayerZip,  CheckNumber, CreatedBy, CreatedOn, IsActive, IsDeleted)
    VALUES (
	JSON_VALUE(@jsonData, '$.paid_date'),
    JSON_VALUE(@jsonData, '$.payer_state'),
    JSON_VALUE(@jsonData, '$.payer_companyid'),
    JSON_VALUE(@jsonData, '$.payer_addr_1'),
    JSON_VALUE(@jsonData, '$.prov_routing'),
    JSON_VALUE(@jsonData, '$.payer_routing'),
    JSON_VALUE(@jsonData, '$.payer_city'),
    JSON_VALUE(@jsonData, '$.eraid'),
    JSON_VALUE(@jsonData, '$.payment_format'),
    JSON_VALUE(@jsonData, '$.payer_name'),
    JSON_VALUE(@jsonData, '$.paid_amount'),
    JSON_VALUE(@jsonData, '$.prov_account'),
    JSON_VALUE(@jsonData, '$.payer_account'),
    JSON_VALUE(@jsonData, '$.payment_method'),
    JSON_VALUE(@jsonData, '$.payer_zip'),

    JSON_VALUE(@jsonData, '$.check_number'),
	0,
	GETDATE(),
	1,
	0); -- Insert values from JSON
 
    -- Get the PaymentId of the inserted PaymentDetails record
    DECLARE @paymentId INT = SCOPE_IDENTITY();
 
    -- Step 2: Parse JSON and iterate over claims
    DECLARE @claimsJSON NVARCHAR(MAX);
    DECLARE @ERAClaimId INT;
	DECLARE @ClaimId INT;
    DECLARE @chargesJSON NVARCHAR(MAX);
    DECLARE @chargeId INT;
    DECLARE @adjustmentsJSON NVARCHAR(MAX);
	DECLARE @patientId INT;
	DECLARE @insuranceId INT;
	DECLARE @AdjId INT;
	DECLARE @InsuranceTypeId INT;
 
    SET @claimsJSON = (SELECT JSON_QUERY(@jsonData, '$.claim'));
 
    DECLARE claimsCursor CURSOR FOR
        SELECT value FROM OPENJSON(@claimsJSON);
 
    OPEN claimsCursor;
 
    FETCH NEXT FROM claimsCursor INTO @claimsJSON;
 
    WHILE @@FETCH_STATUS = 0
    BEGIN
	(SELECT @patientId= PatientId, @ClaimId=ClaimId from [clm].[Claims] where ClaimId=(SELECT ClaimId from [clm].[SubmittedClaims] where SubmittedClaimId=CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn'))));
	--SET @ClaimId=(SELECT ClaimId from [clm].[Claims] where ClaimId=(SELECT ClaimId from [clm].[SubmittedClaims] where SubmittedClaimId=CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn'))));
--	SET @insuranceId=(SELECT PatientInsuranceId from [clm].[Claims] where ClaimId=(SELECT ClaimId from [clm].[SubmittedClaims] where SubmittedClaimId=CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn'))));
	SET @insuranceId=(SELECT PatientInsuranceId from [clm].[SubmittedClaims] where SubmittedClaimId=CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn'))); 
   SET @InsuranceTypeId =(SELECT InsuranceTypeId from [clm].[SubmittedClaims] where SubmittedClaimId=CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn'))); 
	  -- Insert into Claims table and retrieve ClaimId
        INSERT INTO [clm].[ERAClaim] (PaymentId, FromDos, TotalPaid, ThruDos, StatusCode, PayerIcn,  Pcn, TotalCharge, CreatedBy, CreatedOn, IsActive, IsDeleted)
        VALUES (
		 @paymentId,
    JSON_VALUE(@claimsJSON, '$.from_dos'),

    JSON_VALUE(@claimsJSON, '$.total_paid'),
    JSON_VALUE(@claimsJSON, '$.thru_dos'),
    JSON_VALUE(@claimsJSON, '$.status_code'),
    JSON_VALUE(@claimsJSON, '$.payer_icn'),
    CONVERT(INT,JSON_VALUE(@claimsJSON, '$.pcn')),
    JSON_VALUE(@claimsJSON, '$.total_charge'),
	0,
	GETDATE(),
	1,
	0); -- Insert values from @claimsJSON
 
        -- Get the ClaimId of the inserted Claims record
        SET @ERAClaimId = SCOPE_IDENTITY();
 
        -- Parse JSON and iterate over charges for the current claim
        --SET @chargesJSON = (SELECT JSON_QUERY(@claimsJSON, '$.charge') FROM OPENJSON(@claimsJSON));
		SET @chargesJSON = (SELECT JSON_QUERY(@claimsJSON, '$.charge')) ;
 
		----update claim status
 
		UPDATE  [clm].[Claims] SET ClaimStatus=(select MasterClaimStatusId from [mst].[MasterClaimStatus] where StatusName='EDI Response') where ClaimId=@ClaimId;
        DECLARE chargesCursor CURSOR FOR
            SELECT value FROM OPENJSON(@chargesJSON);
 
        OPEN chargesCursor;
 
        FETCH NEXT FROM chargesCursor INTO @chargesJSON;
 
        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Insert into Charges table and retrieve ChargeId
            INSERT INTO [clm].[ERACharge] (ERAClaimId, ChgId, Mod4, FromDos, Paid, Allowed, ProcCode, ChargeAmt, ThruDos, Mod1, Mod3, Mod2, Units, CreatedBy, CreatedOn, IsActive, IsDeleted)
            VALUES (
			@ERAClaimId,
    JSON_VALUE(@chargesJSON, '$.chgid'),
    JSON_VALUE(@chargesJSON, '$.mod4'),
    JSON_VALUE(@chargesJSON, '$.from_dos'),
    JSON_VALUE(@chargesJSON, '$.paid'),
    JSON_VALUE(@chargesJSON, '$.allowed'),
    JSON_VALUE(@chargesJSON, '$.proc_code'),
    JSON_VALUE(@chargesJSON, '$.charge'),
    JSON_VALUE(@chargesJSON, '$.thru_dos'),
    JSON_VALUE(@chargesJSON, '$.mod1'),
    JSON_VALUE(@chargesJSON, '$.mod3'),
    JSON_VALUE(@chargesJSON, '$.mod2'),
    JSON_VALUE(@chargesJSON, '$.units'),
	0,
	GETDATE(),
	1,
	0); -- Insert values from @chargesJSON
 
	
 
 
 
            -- Get the ChargeId of the inserted Charges record
            SET @chargeId = SCOPE_IDENTITY();
			INSERT INTO [clm].[ClaimServiceLinePaymentDetails]
           ([ServiceLineId]
           ,[Amount]
           ,[DescriptionType]
           ,[PaymentTypeId]
           ,[AdjustmentGroupCode]
           ,[AdjustmentReasonCode]
           ,[PatientInsuranceId]
           ,[PatientId]
           ,[PaymentDate]
           ,[Notes]
           ,[CreditDebitFlagCode]
           ,[PaymentMethodCode]
           ,[EDIReferenceNumber]
           ,[ResponseProductionDate]
           ,[SenderDFIType]
           ,[SenderDFINumber]
           ,[SenderAccountNumberQualifier]
           ,[SenderAccountNumber]
           ,[ReceiverDFIType]
           ,[ReceiverDFINumber]
           ,[ReceiverAccountNumberQualifier]
           ,[ReceiverAccountNumber]
           ,[ClaimStatusCode]
           ,[ERAClaimId]
           ,[PaymentCheckDetail]
           ,[CreatedBy]
           ,[CreatedOn]
           ,[CreatedIpAddress]
            ,[IsActive]
           ,[IsDeleted]
           ,[ERAAdjustmentId],
		   [InsuranceTypeId])
     VALUES
           ( JSON_VALUE(@chargesJSON, '$.chgid'),
            JSON_VALUE(@chargesJSON, '$.paid')
           ,null
           ,4
           ,null
           ,null
           ,@insuranceId
           ,@patientId
           ,JSON_VALUE(@jsonData, '$.paid_date')
           ,JSON_VALUE(@jsonData, '$.check_number')
           ,null
           , JSON_VALUE(@jsonData, '$.payment_method')
           ,JSON_VALUE(@jsonData, '$.eraid')
           ,null
           ,null
           ,null
           ,null
           , JSON_VALUE(@jsonData, '$.prov_account')
           ,null
           ,null
           ,null
           , JSON_VALUE(@jsonData, '$.payer_account')
           ,NULL
           ,@ERAClaimId
           ,JSON_VALUE(@jsonData, '$.check_number')
           ,0
           ,GETDATE()
           ,NULL
           ,0
           ,0
           ,NULL
		   ,@InsuranceTypeId)
 
 
            -- Parse JSON and iterate over adjustments for the current charge
            SET @adjustmentsJSON = (SELECT JSON_QUERY(@chargesJSON, '$.adjustment') );
 
            DECLARE adjustmentsCursor CURSOR FOR
                SELECT value FROM OPENJSON(@adjustmentsJSON);
 
            OPEN adjustmentsCursor;
 
            FETCH NEXT FROM adjustmentsCursor INTO @adjustmentsJSON;
 
            WHILE @@FETCH_STATUS = 0
            BEGIN
                -- Insert into Adjustments table
                INSERT INTO [clm].[ERAAdjustments] ( ChargeId, Amount, [Group], Code, CreatedBy, CreatedOn, IsActive, IsDeleted)
                VALUES (
				@chargeId,
    JSON_VALUE(@adjustmentsJSON, '$.amount'),
    JSON_VALUE(@adjustmentsJSON, '$.group'),
    JSON_VALUE(@adjustmentsJSON, '$.code'),
	0,
	GETDATE(),
	0,
	0); -- Insert values from @adjustmentsJSON
 
	SET @AdjId = SCOPE_IDENTITY();
	INSERT INTO [clm].[ClaimServiceLinePaymentDetails]
           ([ServiceLineId]
           ,[Amount]
           ,[DescriptionType]
           ,[PaymentTypeId]
           ,[AdjustmentGroupCode]
           ,[AdjustmentReasonCode]
           ,[PatientInsuranceId]
           ,[PatientId]
           ,[PaymentDate]
           ,[Notes]
           ,[CreditDebitFlagCode]
           ,[PaymentMethodCode]
           ,[EDIReferenceNumber]
           ,[ResponseProductionDate]
           ,[SenderDFIType]
           ,[SenderDFINumber]
           ,[SenderAccountNumberQualifier]
           ,[SenderAccountNumber]
           ,[ReceiverDFIType]
           ,[ReceiverDFINumber]
           ,[ReceiverAccountNumberQualifier]
           ,[ReceiverAccountNumber]
           ,[ClaimStatusCode]
           ,[ERAClaimId]
           ,[PaymentCheckDetail]
           ,[CreatedBy]
           ,[CreatedOn]
           ,[CreatedIpAddress]
            ,[IsActive]
           ,[IsDeleted]
           ,[ERAAdjustmentId]
		   ,[InsuranceTypeId])
     VALUES
           ( JSON_VALUE(@chargesJSON, '$.chgid'),
             JSON_VALUE(@adjustmentsJSON, '$.amount')
           ,null
           ,6
           , JSON_VALUE(@adjustmentsJSON, '$.group')
           ,JSON_VALUE(@adjustmentsJSON, '$.code')
           ,@insuranceId
           ,@patientId
           ,JSON_VALUE(@jsonData, '$.paid_date')
           ,JSON_VALUE(@jsonData, '$.check_number')
           ,null
           , JSON_VALUE(@jsonData, '$.payment_method')
           ,JSON_VALUE(@jsonData, '$.eraid')
           ,null
           ,null
           ,null
           ,null
           , JSON_VALUE(@jsonData, '$.prov_account')
           ,null
           ,null
           ,null
           , JSON_VALUE(@jsonData, '$.payer_account')
           ,NULL
           ,@ERAClaimId
           ,JSON_VALUE(@jsonData, '$.check_number')
           ,0
           ,GETDATE()
           ,NULL
           ,0
           ,0
           ,@AdjId,
		   @InsuranceTypeId)
 
                FETCH NEXT FROM adjustmentsCursor INTO @adjustmentsJSON;
            END
 
            CLOSE adjustmentsCursor;
            DEALLOCATE adjustmentsCursor;
 
            FETCH NEXT FROM chargesCursor INTO @chargesJSON;
        END
 
        CLOSE chargesCursor;
        DEALLOCATE chargesCursor;
 
        FETCH NEXT FROM claimsCursor INTO @claimsJSON;
    END
 
    CLOSE claimsCursor;
    DEALLOCATE claimsCursor;
END
 
 
 
--select * from [clm].[ClaimServiceLinePaymentDetails]
-- select * from  [clm].[SubmittedClaims]
-- SELECT PatientInsuranceId,* from [clm].[Claims] where ClaimId