-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
--select [dbo].[udf_clmGetAdjMinusForPatientLedger](211,'claimServiceLine', 'insurance')
--(select [dbo].udf_clmGetAdjMinusForPatientLedger(682,'claimserviceline','insurance'))
CREATE   FUNCTION [dbo].[udf_clmGetAdjMinusForPatientLedger] (
	@Id INT
	,@EntityType VARCHAR(50)
	,@PaymentSource VARCHAR(50)
	)
RETURNS DECIMAL(18, 2)

BEGIN
	DECLARE @Amount DECIMAL(18, 2) = 0.0

	IF (lower(@PaymentSource) = 'insurance')
	BEGIN
		IF (lower(@EntityType) = 'claimserviceline')
		BEGIN
			SET @Amount = isnull((
						SELECT sum(CSPD.Amount)
						FROM [clm].[ClaimServiceLinePaymentDetails] CSPD
						INNER JOIN [mst].[MasterPaymentTypes] MPT ON CSPD.PaymentTypeId = MPT.MasterPaymentTypeId
							AND MPT.IsDeleted = 0
						WHERE CSPD.ServiceLineId = @Id
							AND upper([MPT].[Key]) IN ('ADJUSTMENT_MINUS') and MPT.AssociatedEntity = 'INSURANCE'
							AND CSPD.IsDeleted = 0
							AND CSPD.IsActive = 1
							AND (CSPD.AdjustmentGroupCode not in ('PR','OA')
							or CSPD.AdjustmentGroupCode is null) 
						), 0)
		END
		ELSE IF (lower(@EntityType) = 'claims')
		BEGIN
			SET @Amount = isnull((
						SELECT sum(CSPD.Amount)
						FROM [clm].[ClaimServiceLinePaymentDetails] CSPD
						INNER JOIN [mst].[MasterPaymentTypes] MPT ON CSPD.PaymentTypeId = MPT.MasterPaymentTypeId
							AND MPT.IsDeleted = 0
						WHERE CSPD.ServiceLineId IN (
								SELECT [ClaimServiceLineId]
								FROM [clm].[ClaimServiceLine]
								WHERE ClaimId = @Id
								)
							AND upper([MPT].[Key]) IN ('ADJUSTMENT_MINUS') and MPT.AssociatedEntity = 'INSURANCE'
							AND CSPD.IsDeleted = 0
							AND CSPD.IsActive = 1
							AND (CSPD.AdjustmentGroupCode not in ('PR','OA')
							or CSPD.AdjustmentGroupCode is null) 
						), 0)
		END
	END
	ELSE IF (lower(@PaymentSource) = 'patient')
	BEGIN
		IF (lower(@EntityType) = 'claimserviceline')
		BEGIN
			SET @Amount = isnull((
						SELECT sum(CSPD.Amount)
						FROM [clm].[ClaimServiceLinePaymentDetails] CSPD
						INNER JOIN [mst].[MasterPaymentTypes] MPT ON CSPD.PaymentTypeId = MPT.MasterPaymentTypeId
							AND MPT.IsDeleted = 0
						WHERE CSPD.ServiceLineId = @Id
							AND upper([MPT].[Key]) IN ('ADJUSTMENT_MINUS')
							AND CSPD.IsDeleted = 0
							AND CSPD.IsActive = 1
							AND upper([MPT].[AssociatedEntity]) IN ('PATIENT')
							--AND CSPD.AdjustmentGroupCode <> 'PR'
							--AND CSPD.AdjustmentGroupCode <> 'OA'
						), 0)
		END
		ELSE IF (lower(@EntityType) = 'claims')
		BEGIN
			SET @Amount = isnull((
						SELECT sum(CSPD.Amount)
						FROM [clm].[ClaimServiceLinePaymentDetails] CSPD
						INNER JOIN [mst].[MasterPaymentTypes] MPT ON CSPD.PaymentTypeId = MPT.MasterPaymentTypeId
							AND MPT.IsDeleted = 0
						WHERE CSPD.ServiceLineId IN (
								SELECT [ClaimServiceLineId]
								FROM [clm].[ClaimServiceLine]
								WHERE ClaimId = @Id
								)
							AND upper([MPT].[Key]) IN ('ADJUSTMENT_MINUS')
							AND CSPD.IsDeleted = 0
							AND CSPD.IsActive = 1
								AND upper([MPT].[AssociatedEntity]) IN ('PATIENT')
							--AND CSPD.AdjustmentGroupCode <> 'PR'
							--AND CSPD.AdjustmentGroupCode <> 'OA'
						), 0)
		END
	END

	RETURN @Amount
END