using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class ClaimModel
    {
        public int PatientEncounterId { get; set; }
        public int ClaimId { get; set; }
        public int ClaimMDId { get; set; }
        public string LastClaimMsgID { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int ClinicianId { get; set; }
        public string Clinician { get; set; }
        public string RenderingProvider { get; set; }
        public int RenderingProviderId { get; set; }
        public string Payer { get; set; }
        public int PatientInsuranceId { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalRecords { get; set; }
        public string AdditionalClaimInfo { get; set; }
        public int ServiceLocationId { get; set; }
        public string XmlString { get; set; }  //read xml fro claim encounters
        public List<ClaimEncountersModel> ClaimEncounters { get; set; }
        public List<ClaimServiceLineModel> ClaimServiceLines { get; set; }
        public decimal Balance { get; set; }
        public int SubmissionType { get; set; }
        public bool IsEDIPayer { get; set; }
        public int PayerId { get; set; }
        public int? ClaimPaymentStatusId { get; set; }
        public string IsDocsAudited { get; set; }
        public string IsTreatmentNotesAudit { get; set; }
        public string IsAssessmentFormAudit { get; set; }
        public string IsTreatmentPlanAudit { get; set; }
    }
    public class ClaimsFullDetailModel
    {
        public List<ClaimModel> Claims { get; set; }
        public List<ClaimServiceLineModel> ClaimServiceLines { get; set; }
    }

    public class ClaimBalanceModel
    {
        public int ClaimId { get; set; }
        public decimal BalanceAmount { get; set; }
    }

    public class Payer
    {
        public string Payer_Name { get; set; }

        public string PayerId { get; set; }
    }

    public class GetPlaceOfService
    {
        public int PlaceOfServiceId { get; set; }
        public string PlaceOfServiceName { get; set; }
    }
    public class GetERAResponseVm
    {
        public int TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public List<ERAResponseData> ERAResponses { get; set; }

    }

    public class ERAResponseData
    {
        public int ClaimId { get; set; }
        public int ERAResponseId { get; set; }
        public int? last_eraid { get; set; }
        public string? check_number { get; set; }
        public string? payer_companyid { get; set; }
        public string? paid_amount { get; set; }
        public string? payment_format { get; set; }
        public string? payerid { get; set; }
        public string? prov_name { get; set; }
        public int? eraid { get; set; }
        public string? prov_account { get; set; }
        public string? payment_method { get; set; }
        public string? paid_date { get; set; }
        public string? payer_name { get; set; }
        public string? pcn { get; set; }
        public string? claim_received_date { get; set; }
        public string? total_paid { get; set; }
        public string? chgid { get; set; }
        public string? TotalCharge { get; set; }
    }

    public class EradataModel
    {
        public string? last_eraid { get; set; }
        public string? check_number { get; set; }
        public string? prov_npi { get; set; }
        public string? payer_companyid { get; set; }
        public string? paid_amount { get; set; }
        public string? prov_state { get; set; }
        public string? payment_format { get; set; }
        public string? prov_taxid { get; set; }
        public string? payer_city { get; set; }
        public string? payerid { get; set; }
        public string? prov_zip { get; set; }
        public string? prov_name { get; set; }
        public string? eraid { get; set; }
        public string? payer_state { get; set; }
        public string? prov_account { get; set; }
        public string? prov_city { get; set; }
        public string? payment_method { get; set; }
        public string? paid_date { get; set; }
        public string? prov_addr_1 { get; set; }
        public string? payer_name { get; set; }
        public string? payer_account { get; set; }

        public PaymentDetailsModel paymentDetails { get; set; }
    }
    public class EradataList
    {
        public string? pat_name_f { get; set; }
        public string? pcn { get; set; }
        public string? place_of_service { get; set; }
        public string? pat_name_l { get; set; }
        //public List<Eracharge> charge { get; set; }
        public string? ins_number { get; set; }
        public string? ins_name_l { get; set; }
        public string? ins_name_f { get; set; }
        public string? claim_received_date { get; set; }
        public string? total_paid { get; set; }
        public string? total_charge { get; set; }
        public string? status_code { get; set; }
        public string? from_dos { get; set; }
        public string? thru_dos { get; set; }
    }

    public class Eracharge
    {
        public string? chgid { get; set; }
        public string? proc_code { get; set; }
        public string? allowed { get; set; }
        public string? units { get; set; }
        public string? charge { get; set; }
        public string? paid { get; set; }
        public string? from_dos { get; set; }

    }

    public class ERADetailPdfModel
    {
        public List<string> data { get; set; }

    }

    public class ERAResponseModel
    {
        public string last_eraid { get; set; }
        public List<ERAResponseList> era { get; set; }

    }
    public class ERAResponseList
    {
        public string paid_date { get; set; }
        public string payer_name { get; set; }
        public string paid_amount { get; set; }
        public string eraid { get; set; }
        public string prov_name { get; set; }
        public string check_number { get; set; }
        public string payerid { get; set; }
    }


    public class ClaimsTarModel
    {
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int ClinicianId { get; set; }
        public string Clinician { get; set; }
        public string RenderingProvider { get; set; }
        public int RenderingProviderId { get; set; }
        public string Payer { get; set; }
        public int PatientInsuranceId { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalRecords { get; set; }
        public string AdditionalClaimInfo { get; set; }
        public int ServiceLocationId { get; set; }
        public string XmlString { get; set; }
        public decimal Balance { get; set; }
        public int SubmissionType { get; set; }
        public bool IsEDIPayer { get; set; }
        public int PayerId { get; set; }
        public int? ClaimPaymentStatusId { get; set; }
        public string IsDocsAudited { get; set; }
        public string IsTreatmentNotesAudit { get; set; }
        public string IsAssessmentFormAudit { get; set; }
        public string IsTreatmentPlanAudit { get; set; }
        public int Id { get; set; }
        public string ServiceCode { get; set; }
        public decimal Rate { get; set; }
        public string Quantity { get; set; }
        public string Value { get; set; }
        public string Modifier1 { get; set; }
        public string Modifier2 { get; set; }
        public string Modifier3 { get; set; }
        public string Modifier4 { get; set; }
        public string Description { get; set; }
        public bool IsBillable { get; set; }
        public int? PatientAddressID { get; set; }
        public int? OfficeAddressID { get; set; }
        public int? CustomAddressID { get; set; }
        public string CustomAddress { get; set; }
        public decimal? RateModifier1 { get; set; }
        public decimal? RateModifier2 { get; set; }
        public decimal? RateModifier3 { get; set; }
        public decimal? RateModifier4 { get; set; }
        public int ServiceFacilityCode { get; set; }
        public bool IsMultiplePractitioner { get; set; }
        public bool IsTargetBilling { get; set; } = true;
        public string StaffNames { get; set; }
    }
}

