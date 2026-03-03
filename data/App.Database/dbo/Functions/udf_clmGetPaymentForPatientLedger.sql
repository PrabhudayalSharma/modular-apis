-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
-- select [dbo].[udf_clmGetPaymentForPatientLedger](  217, 'claims','patient')
-- (SELECT [dbo].[udf_clmGetPaymentForPatientLedger](479, 'claimserviceline', 'patient'))
CREATE   FUNCTION [dbo].[udf_clmGetPaymentForPatientLedger]
(  
@Id int,  
@EntityType varchar(50),  
@PaymentSource varchar(50)  
)  
returns decimal(18,2)  
Begin  
declare @Amount decimal(18,2)=0.0  
if(lower(@PaymentSource)='insurance')  
Begin  
if(lower(@EntityType)='claimserviceline')  
Begin  
set @Amount=isnull((select sum(CSPD.Amount) from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId=@Id  
   and upper([MPT].[Key]) in ('CHEQUE_INS','DIRECT_DEPOSIT','ACH','CHK','BOP','FWT','NON')  
   and CSPD.PatientInsuranceId>0  
   and CSPD.IsDeleted=0 and CSPD.IsActive =1 
   ),0)  
End  
else if(lower(@EntityType)='claims')  
Begin  
set @Amount=isnull((select sum(CSPD.Amount)  from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId in (select [ClaimServiceLineId] from [clm].[ClaimServiceLine] where ClaimId =@Id)  
   and upper([MPT].[Key]) in ('CHEQUE_INS','DIRECT_DEPOSIT','ACH','CHK','BOP','FWT','NON')  
   and CSPD.PatientInsuranceId>0  
   and CSPD.IsDeleted=0  and CSPD.IsActive =1 
   ),0)  
End  
End  
else if(lower(@PaymentSource)='patient')  
Begin  
if(lower(@EntityType)='claimserviceline')  
Begin  

set @Amount=isnull((select sum(CSPD.Amount) from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId=@Id  
   and CSPD.PatientId>0  
   and upper([MPT].[Key]) in ('CASH','CHEQUE','PAYARC')  
   and CSPD.IsDeleted=0  and CSPD.IsActive =1 
   ),0)  
End  
else if(lower(@EntityType)='claims')  
Begin  
set @Amount=isnull((select sum(CSPD.Amount)  from [clm].[ClaimServiceLinePaymentDetails] CSPD  
   inner join [mst].[MasterPaymentTypes]  MPT on CSPD.PaymentTypeId=MPT.MasterPaymentTypeId and MPT.IsDeleted=0  
   where CSPD.ServiceLineId in (select [ClaimServiceLineId] from [clm].[ClaimServiceLine] where  ClaimId =@Id)  
   and CSPD.PatientId>0  
   and upper([MPT].[Key]) in  ('CASH','CHEQUE','PAYARC')  
   and CSPD.IsDeleted=0  and CSPD.IsActive =1 
   ),0)  
End  
End  
  
return @Amount  
End