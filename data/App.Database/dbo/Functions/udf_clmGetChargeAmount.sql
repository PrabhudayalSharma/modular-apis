-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- (select [dbo].[udf_clmGetChargeAmount] (666,'claimserviceline'))
-- (select [dbo].[udf_clmGetChargeAmount](371 , 'claims'))
-- =============================================
CREATE   FUNCTION [dbo].[udf_clmGetChargeAmount] (
	@Id INT
	,@EntityType VARCHAR(50)
	)
RETURNS DECIMAL(18, 2)
AS
BEGIN
	DECLARE @Amount DECIMAL(18, 2) = 0.0

	IF (lower(@EntityType) = 'claimserviceline')
	BEGIN
		SET @Amount = isnull((
					SELECT Sum(CPD.Amount)
					FROM [clm].[ClaimServiceLine] CSL
					INNER JOIN [clm].[ClaimServiceLinePaymentDetails] CPD ON CSL.[ClaimServiceLineId] = CPD.ServiceLineId
					--INNER JOIN [mst].[MasterAdjustmentType] MAT ON MAT.MasterAdjustmentTypeId = CPD.MasterAdjustmentTypeId
					--INNER JOIN [mst].[MasterPaymentTypes] MPT ON MPT.MasterPaymentTypeId = MAT.PaymentType
					INNER JOIN [mst].[MasterPaymentTypes] MPT ON MPT.MasterPaymentTypeId = CPD.PaymentTypeId
					WHERE CSL.ClaimServiceLineId = @Id
						AND MPT.[Key] = 'ADJUSTMENT_PlUS'
						AND MPT.AssociatedEntity = 'PATIENT'
					), 0)
	END
  ELSE IF (LOWER(@EntityType) = 'claims')
    BEGIN
        WITH CTE AS (
            SELECT 
                CSL.Rate,
                CSL.Quantity,
                ISNULL((
                    SELECT SUM(CPD.Amount)
                    FROM [clm].[ClaimServiceLinePaymentDetails] CPD
					--INNER JOIN [mst].[MasterAdjustmentType] MAT ON MAT.MasterAdjustmentTypeId = CPD.MasterAdjustmentTypeId
					--INNER JOIN [mst].[MasterPaymentTypes] MPT ON MPT.MasterPaymentTypeId = MAT.PaymentType
					INNER JOIN [mst].[MasterPaymentTypes] MPT ON MPT.MasterPaymentTypeId = CPD.PaymentTypeId
                    WHERE CPD.ServiceLineId = CSL.ClaimServiceLineId
                      AND MPT.[Key] = 'ADJUSTMENT_PlUS' 
                      AND MPT.AssociatedEntity = 'PATIENT'
                ), 0) AS ChargeAmount
            FROM 
                [clm].[ClaimServiceLine] CSL
            WHERE 
                CSL.ClaimId = @Id
        )
        SELECT @Amount = ISNULL(SUM((Rate + ChargeAmount) * Quantity), 0)
        FROM CTE;
    END

    RETURN @Amount;
END