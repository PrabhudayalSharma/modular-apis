-- usp_clmGetChargesPayDetailsByServiceId 22
CREATE PROCEDURE [dbo].[usp_clmGetChargesPayDetailsByServiceId] @ClaimServiceLineId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AppointmentId INT,
            @ClaimId INT;

    SET @ClaimId =
    (
        SELECT ClaimId
        FROM [clm].[ClaimServiceLine]
        WHERE [ClaimServiceLineId] = @ClaimServiceLineId
    );
    SET @AppointmentId =
    (
        SELECT AppointmentId FROM [clm].[Claims] WHERE ClaimId = @ClaimId
    );
	print @AppointmentId
	print @ClaimId
    SELECT ClPD.ClaimServiceLinePaymentDetailsId as ClaimServiceLineId,
           Cl.DOS,
           CSL.ServiceCode,
           Ps.[PlaceOfServiceName] AS POS,
           Mem.FirstName + ' ' + Mem.LastName AS ProviderName,
           PaymentDate AS PaidDate,
           CSL.Rate AS Charge,
           INSC.[Name] AS InsuranceCompany,
           ClPD.PaymentCheckDetail AS CheckNumber,
           CLPD.Notes,
           Payt.[Key] AS PaymentType,
           Payt.AssociatedEntity,
           CSL.ClaimServiceLineId,
           CSL.Quantity AS Unit,
           Case
               when ClPD.PaymentTypeId = 6 then
                   COALESCE(ClPD.Amount, 0.00)
           END as TotalAdjustments,
           Case
               when ClPD.PaymentTypeId = 8 then
                   COALESCE(ClPD.Amount, 0.00)
           END as TotalAdjustments,
           Case
               When ClPD.PaymentTypeId = 7 then
                   COALESCE(ClPD.Amount, 0.00)
               When Payt.[Key] = 'CHK' then
                   COALESCE(ClPD.Amount, 0.00)
           END as Paid,
           ClPD.EDIReferenceNumber,
           CRG.Allowed,
           EADJ.[Group] + '' + EADJ.Code as ReasonCodes,
           ClPD.InsuranceTypeId as InsuranceTypeId
    FROM [clm].[ClaimServiceLinePaymentDetails] ClPD
        inner JOIN [mst].[MasterPaymentTypes] Payt
            ON ClPD.PaymentTypeId = Payt.MasterPaymentTypeId
        inner JOIN [clm].[ClaimServiceLine] CSL
            ON CSL.[ClaimServiceLineId] = ClPD.ServiceLineId
        inner JOIN [clm].Claims Cl
            ON CL.ClaimId = CSL.ClaimId
        left JOIN [mst].[MasterPlaceOfService] Ps
            ON Ps.[PlaceOfServiceId] = CSL.PlaceOfService
        left JOIN [org].[OrgMemberInfo] Mem
            ON Mem.OrgMemberId = CSL.ClinicianId
        LEFT JOIN [pat].[ClientInsuranceAndSubscriberInfo] PatIn
            ON PatIn.[ClientInsuranceAndSubscriberInfoId] = ClPD.PatientInsuranceId
        LEFT JOIN [clm].[InsuranceCompanies] INSC
            on INSC.[InsuranceCompanyId] = PatIn.InsuranceCompanyId
        LEFT JOIN [clm].[ERAAdjustments] EADJ
            ON EADJ.ERAAdjustmentId = ClPD.ERAAdjustmentId
        LEFT JOIN [clm].[ERACharge] CRG
            ON CRG.ERAChargeId = EADJ.ChargeId
    WHERE ClPD.ServiceLineId = @ClaimServiceLineId
          and ClPD.Isdeleted = 0
          and ClPD.IsActive = 1
END