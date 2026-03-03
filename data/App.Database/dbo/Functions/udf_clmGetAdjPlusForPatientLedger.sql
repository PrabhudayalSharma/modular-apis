-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
--select [dbo].[udf_clmGetAdjMinusForPatientLedger](211,'claimServiceLine', 'insurance')
CREATE   FUNCTION [dbo].[udf_clmGetAdjPlusForPatientLedger] 
(  
	@Id int,
	@EntityType varchar(50),
	@PaymentSource varchar(50)  
)  
RETURNS DECIMAL(18, 2)
BEGIN  
DECLARE @Amount DECIMAL(18, 2) = 0.0;

IF(lower(@PaymentSource)='insurance')  
BEGIN  
IF(lower(@EntityType)='claimserviceline')  
BEGIN  
set @Amount=isnull((select sum(CSPD.Amount) from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId=@Id  
   and upper([MPT].[Key]) in ('ADJUSTMENT_PLUS')  
   and CSPD.IsDeleted=0   and  CSPD.AdjustmentGroupCode <> 'PR'
   ),0)  
  
End  
else if(lower(@EntityType)='claims')  
Begin  
set @Amount=isnull((select sum(CSPD.Amount)  from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId in (select [ClaimServiceLineId] from [clm].[ClaimServiceLine] where ClaimId =@Id)  
   and upper([MPT].[Key]) in ('ADJUSTMENT_PLUS')  
   and CSPD.IsDeleted=0   and   CSPD.AdjustmentGroupCode <> 'PR'
   ),0)  
End  
End  
return @Amount;
End