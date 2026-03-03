-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE   FUNCTION [dbo].[udf_clmGetPatientResponsibility]
(  
@Id int,  
@EntityType varchar(50),  
@PaymentSource varchar(50)  
)
returns decimal(18,2) 
AS
BEGIN
declare @Amount decimal(18,2)=0.0 
	if(lower(@PaymentSource)='Patient')  
Begin  
if(lower(@EntityType)='claimserviceline')  
Begin  
set @Amount=isnull((select sum(ADJ.Amount) from [clm].[ERAAdjustments] ADJ  
  -- inner join MasterPaymentType  MPT on CSPD.PaymentTypeId=MPT.Id and MPT.IsDeleted=0  
   where ADJ.ChargeId=(select ERAChargeId from [clm].[ERACharge] where ChgId=@Id)  
   --and upper([MPT].[Key]) in ('ADJUSTMENT_MINUS')  
   and ADJ.IsDeleted=0 and ADJ.[Group]='PR' 
   ),0)  
  
End  
else if(lower(@EntityType)='claims')  
Begin  
set @Amount=isnull((select sum(ADJ.Amount) from [clm].[ERAAdjustments] ADJ  
  -- inner join MasterPaymentType  MPT on CSPD.PaymentTypeId=MPT.Id and MPT.IsDeleted=0  
   where ADJ.ChargeId in (select ERAChargeId from [clm].[ERACharge] where ERAClaimId in (select ERAClaimId from [clm].[ERAClaim] where pcn in (select top(1) SubmittedClaimId from [clm].[SubmittedClaims] where claimId=@Id order by createdOn desc)))  
   --and upper([MPT].[Key]) in ('ADJUSTMENT_MINUS')  
   and ADJ.IsDeleted=0  and ADJ.[Group]='PR'
   ),0) 
End  
End  
return @Amount  
End