-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	Calculate balance for claims or claim service lines based on payment source
-- =============================================
-- (select [dbo].[udf_clmGetBalances](220 , 'claims', 'insurance'))
-- (select [dbo].[udf_clmGetBalances](235 , 'claims', 'insurance') )
-- select [dbo].[udf_clmGetBalances](316 , 'claimserviceline', 'patient') 
-- (select [dbo].[udf_clmGetBalances](235 , 'claims', 'patient') ) 
--    (select [dbo].[udf_clmGetBalances](217 , 'claims', 'insurance') )
--   SELECT [dbo].[udf_clmGetBalances](366, 'claims', 'total')
-- SELECT [dbo].[udf_clmGetBalances](366, 'claims', 'insurance')
CREATE   FUNCTION [dbo].[udf_clmGetBalances]
(
	@Id INT,
	@EntityType VARCHAR(50),
	@PaymentSource VARCHAR(50)
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE
        @Balance DECIMAL(18,2) = 0.0,
        @TotalAmount DECIMAL(18,2),
        @InsurancePayments DECIMAL(18,2) = (SELECT [dbo].[udf_clmGetPaymentForPatientLedger](@Id, @EntityType, 'Insurance')),
        @InsuranceAdjustments DECIMAL(18,2) =(select((SELECT [dbo].[udf_clmGetAdjMinusForPatientLedger](@Id, @EntityType, 'Insurance')) -(SELECT [dbo].[udf_clmGetAdjPlusForPatientLedger](@Id, @EntityType, 'Insurance')))),
        @PatientPayments DECIMAL(18,2) = (SELECT [dbo].[udf_clmGetPaymentForPatientLedger](@Id, @EntityType, 'Patient')),
        @PatientAdjustments DECIMAL(18,2) = (select((SELECT [dbo].[udf_clmGetAdjMinusForPatientLedger](@Id, @EntityType, 'Patient'))-(SELECT [dbo].[udf_clmGetAdjPlusForPatientLedger](@Id, @EntityType, 'Patient')))),
		@PatientBalance DECIMAL(18,2) =  ISNULL((SELECT SUM(ADJ.Amount)
                                       FROM [clm].[ERAAdjustments] ADJ
                                       WHERE ADJ.ChargeId IN (
                                           SELECT ERAChargeId
                                           FROM [clm].[ERACharge]
                                           WHERE ERAClaimId IN (
                                               SELECT ERAClaimId
                                               FROM [clm].[ERAClaim]
                                               WHERE pcn IN (
                                                   SELECT SubmittedClaimId
                                                   FROM [clm].[SubmittedClaims]
                                                   WHERE claimId = @Id
                                                
                                               )
                                           )
                                       )
                                       AND ADJ.IsDeleted = 0
									   AND ADJ.IsActive = 1
                                       AND ADJ.[Group] = 'PR'), 0);
    -- Determine the total amount based on PaymentSource and EntityType
    IF LOWER(@PaymentSource) = 'insurance'
    BEGIN
        IF LOWER(@EntityType) = 'claims'
        BEGIN
         --   SET @TotalAmount = ISNULL((SELECT SUM(TotalAmount) FROM [clm].[ClaimServiceLine] WHERE ClaimId = @Id AND IsDeleted = 0), 0);
              SET @TotalAmount = ISNULL((select [dbo].[udf_clmGetChargeAmount](@Id, 'claims')),0)
		END
        ELSE IF LOWER(@EntityType) = 'claimserviceline'
        BEGIN
            SET @TotalAmount = ISNULL((SELECT TotalAmount FROM [clm].[ClaimServiceLine] WHERE [ClaimServiceLineId] = @Id AND IsDeleted = 0), 0);
        END
    END
    ELSE IF LOWER(@PaymentSource) = 'patient'
    BEGIN
       IF LOWER(@EntityType) = 'claims'
BEGIN
    -- Check if the patient is responsible for the claim
    IF (SELECT IsPatientResponsible FROM [clm].[Claims] WHERE [ClaimId] = @Id) = 1
    BEGIN
        -- Calculate total amount from ClaimServiceLine if patient is responsible
        SET @TotalAmount = ISNULL(
            (SELECT SUM(TotalAmount) 
             FROM [clm].[ClaimServiceLine] 
             WHERE ClaimId = @Id AND IsDeleted = 0), 
            0);
    END
    ELSE
    BEGIN
        -- Calculate total amount from ERAAdjustments if patient is not responsible
        SET @TotalAmount = ISNULL(
            (SELECT SUM(ADJ.Amount)
             FROM [clm].[ERAAdjustments] ADJ
             WHERE ADJ.ChargeId IN (
                 SELECT ERAChargeId
                 FROM [clm].[ERACharge]
                 WHERE ERAClaimId IN (
                     SELECT ERAClaimId
                     FROM [clm].[ERAClaim]
                     WHERE pcn IN (
                         SELECT SubmittedClaimId
                         FROM [clm].[SubmittedClaims]
                         WHERE ClaimId = @Id
                     )
                 )
             )
             AND ADJ.IsDeleted = 0
			  AND ADJ.IsActive = 1
             AND ADJ.[Group] = 'PR'), 
        0);
    END
END
        ELSE IF LOWER(@EntityType) = 'claimserviceline'
        BEGIN
            SET @TotalAmount = ISNULL((SELECT SUM(ADJ.Amount)
                                       FROM [clm].[ERAAdjustments] ADJ
                                       WHERE ADJ.ChargeId = (SELECT ERAChargeId FROM [clm].[ERACharge] WHERE ChgId = @Id)
                                       AND ADJ.IsDeleted = 0
                                       AND ADJ.[Group] = 'PR'), 0);
        END
    END
    ELSE IF LOWER(@PaymentSource) = 'total'
    BEGIN
        IF LOWER(@EntityType) = 'claims'
        BEGIN
            --SET @TotalAmount = ISNULL((SELECT SUM(TotalAmount) FROM [clm].[ClaimServiceLine] WHERE ClaimId = 366 AND IsDeleted = 0), 0);
            SET @TotalAmount =  ISNULL((select [dbo].[udf_clmGetChargeAmount](@Id, 'claims')),0);
		END
        ELSE IF LOWER(@EntityType) = 'claimserviceline'
        BEGIN
            SET @TotalAmount = ISNULL((SELECT TotalAmount FROM [clm].[ClaimServiceLine] WHERE [ClaimServiceLineId] = @Id AND IsDeleted = 0), 0);
        END
    END

    -- Calculate balance

	  IF LOWER(@PaymentSource) = 'insurance'
	BEGIN
	IF (SELECT IsPatientResponsible FROM [clm].[Claims] WHERE [ClaimId] = @Id) = 1
    BEGIN
	  SET @Balance = 0
	end
	else
	BEGIN
    SET @Balance = @TotalAmount -(@InsurancePayments+@InsuranceAdjustments+@PatientBalance)-(@PatientPayments);
	END
	END

	  ELSE IF LOWER(@PaymentSource) = 'patient'
	  BEGIN
    SET @Balance = @TotalAmount - (@PatientPayments + @PatientAdjustments);
	END

	 ELSE IF LOWER(@PaymentSource) = 'total'
	  BEGIN
    SET @Balance = @TotalAmount - (@PatientPayments + @PatientAdjustments)-( @InsurancePayments+@InsuranceAdjustments);
	END
    RETURN @Balance;
END