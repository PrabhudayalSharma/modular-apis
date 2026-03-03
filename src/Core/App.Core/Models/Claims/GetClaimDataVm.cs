using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class GetClaimDataVm
    {
        public int ClaimId { get; set; }
        public int InsuranceCompanyId { get; set; }
        public int? ProviderId { get; set; }
        public string DiagnosisCodePointer1 { get; set; }
        public string DiagnosisCodePointer2 { get; set; }
        public string DiagnosisCodePointer3 { get; set; }
        public string DiagnosisCodePointer4 { get; set; }
        public string AuthorizationNumber { get; set; }
        public int? ClinicianId { get; set; }
        public string ProviderAddress { get; set; }
        public string ProviderCity { get; set; }
        public string ProviderZiCode { get; set; }
        public string TaxId { get; set; }
        public string NPI { get; set; }
        public string InsuranceID { get; set; }
        public string PatNameForIns { get; set; }
        public DateTime DOS { get; set; }
        public string accept_assign { get; set; }
        public string amount_paid { get; set; }
        public string auto_accident { get; set; }
        public string auto_accident_state { get; set; }
        public string bill_addr_1 { get; set; }
        public string bill_addr_2 { get; set; }
        public string bill_city { get; set; }
        public string bill_id { get; set; }
        public string bill_name { get; set; }
        public string bill_npi { get; set; }
        public string bill_phone { get; set; }
        public string bill_state { get; set; }
        public int bill_stateId { get; set; }
        public string bill_taxid { get; set; }
        public string bill_taxid_type { get; set; }
        public string bill_zip { get; set; }
        public string diag_1 { get; set; }
        public string diag_2 { get; set; }
        public string diag_3 { get; set; }

        public string diag_4 { get; set; }
        public string employment_related { get; set; }
        public string facility_addr_1 { get; set; }
        public string facility_addr_2 { get; set; }
        public string facility_city { get; set; }
        public string facility_id { get; set; }
        public string facility_name { get; set; }
        public string facility_npi { get; set; }
        public string facility_state { get; set; }
        public string facility_zip { get; set; }
        public string hosp_from_date { get; set; }
        public string hosp_thru_date { get; set; }
        public string icn_dcn_1 { get; set; }
        public string ins_addr_1 { get; set; }
        public string ins_addr_2 { get; set; }
        public string ins_city { get; set; }
        public string ins_country { get; set; }
        public string ins_dob { get; set; }
        public string ins_employer { get; set; }
        public string ins_group { get; set; }
        public string ins_name_f { get; set; }
        public string ins_name_l { get; set; }
        public string other_ins_name_l { get; set; }
        public string ins_name_m { get; set; }
        public string ins_number { get; set; }
        public int ins_stateId { get; set; }
        public string other_ins_number { get; set; }
        public string other_payer_name { get; set; }
        public string other_ins_name_f { get; set; }
        public string other_ins_dob { get; set; }
        public string other_ins_sex { get; set; }
        public string ins_phone { get; set; }
        public string ins_plan { get; set; }
        public string ins_sex { get; set; }
        public string ins_state { get; set; }
        public string ins_zip { get; set; }
        public string pat_addr_1 { get; set; }
        public string pat_addr_2 { get; set; }
        public string pat_city { get; set; }
        public string pat_country { get; set; }
        public string pat_dob { get; set; }
        public string pat_name_f { get; set; }
        public string pat_name_l { get; set; }
        public string pat_name_m { get; set; }
        public int StateId { get; set; }
        public string pat_phone { get; set; }
        public string pat_rel { get; set; }
        public string other_pat_rel { get; set; }
        public string pat_sex { get; set; }
        public string pat_state { get; set; }
        public string pat_zip { get; set; }
        public string pay_addr_1 { get; set; }
        public string pay_addr_2 { get; set; }
        public string pay_city { get; set; }
        public string pay_state { get; set; }
        public string pay_zip { get; set; }
        public string payer_addr_1 { get; set; }
        public string payer_addr_2 { get; set; }
        public string payer_city { get; set; }
        public string payer_name { get; set; }
        public string payer_order { get; set; }
        public string payer_state { get; set; }
        public string payer_zip { get; set; }
        public string payerid { get; set; }
        public string pcn { get; set; }
        public string prior_auth { get; set; }
        public string prov_id { get; set; }
        public string prov_name_f { get; set; }
        public string prov_name_l { get; set; }
        public string prov_name_m { get; set; }
        public string prov_npi { get; set; }
        public string TaxIdOrSSN { get; set; }
        public string ref_id { get; set; }
        public string ref_name_f { get; set; }
        public string ref_name_l { get; set; }
        public string ref_name_m { get; set; }
        public string ref_npi { get; set; }
        public string remote_batchid { get; set; }
        public string remote_claimid { get; set; }
        public string remote_fileid { get; set; }
        public string total_charge { get; set; }
        public int relation { get; set; }
        public string other_ins_payment_date { get; set; }
        public List<ServiceLines> ServiceLines { get; set; }
    }

    public class ServiceLines
    {
        public int ClaimServiceLineId { get; set; }
        public string ServiceCode { get; set; }
        public string Modifier1 { get; set; }
        public decimal Rate { get; set; }
        public int Unit { get; set; }
        public int? AppointmentTypeId { get; set; }
        public string PlaceOfService { get; set; }
    }
}
