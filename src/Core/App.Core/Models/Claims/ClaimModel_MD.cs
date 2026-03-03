using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class ClaimModel_MD
    {
        public ClaimModel_MD()
        {
            Charge = new List<Charge>();
        }
        public string fileid { get; set; }
        public ClaimVM claim { get; set; }
        public List<Charge> Charge { get; set; }
    }

    public class SecClaimModel_MD
    {
        public SecClaimModel_MD()
        {
            SecCharge = new List<SecCharge>();
        }
        public string fileid { get; set; }
        public ClaimVM claim { get; set; }
        public List<SecCharge> SecCharge { get; set; }
    }

    public class TriClaimModel_MD
    {
        public TriClaimModel_MD()
        {
            TriCharge = new List<TriCharge>();
        }
        public string fileid { get; set; }
        public ClaimVM1 claim { get; set; }
        public List<TriCharge> TriCharge { get; set; }
    }

    public class MultipleClaimModel_MD
    {
        public MultipleClaimModel_MD()
        {
            Charge = new List<MultipleCharge>();
        }
        public string fileid { get; set; }
        public ClaimVM claim { get; set; }
        public List<MultipleCharge> Charge { get; set; }
    }

    public class ClaimBatch
    {
        public int ClaimBatchId { get; set; }
    }

    public class ClaimInsuranceVM
    {
        public int relation { get; set; }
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
        public string ins_name_m { get; set; }
        public string ins_number { get; set; }
        public string ins_phone { get; set; }
        public string ins_plan { get; set; }
        public string ins_sex { get; set; }
        public string ins_state { get; set; }
        public string ins_zip { get; set; }
        public string payer_name { get; set; }
    }

    public class ClaimVM
    {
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
        public int InsuranceCompanyId { get; set; }
        public DateTime DOS { get; set; }
        public int bill_stateId { get; set; }
        public int ins_stateId { get; set; }
        public int StateId { get; set; }
        public string TaxIdOrSSN { get; set; }
    }

    public class ClaimVM1
    {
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
        public string other_ins_number { get; set; }
        public string other_payer_name { get; set; }
        public string other_ins_name_f { get; set; }
        public string other_ins_dob { get; set; }
        public string other_ins_sex { get; set; }
        public string other_ins_dob_2 { get; set; }
        public string other_ins_sex_2 { get; set; }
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
        public string other_pat_rel_2 { get; set; }
        public string other_payer_name_2 { get; set; }
        public string other_ins_name_f_2 { get; set; }
        public string other_ins_name_l_2 { get; set; }
        public string other_ins_number_2 { get; set; }
        public string amount_paid_2 { get; set; }
    }


    public class MultipleClaimVM
    {
        public int AppointmentId { get; set; }
        public int CliamId { get; set; }
        public int PatientId { get; set; }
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
        public string ins_name_m { get; set; }
        public string ins_number { get; set; }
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
        public string pat_phone { get; set; }
        public string pat_rel { get; set; }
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


        public string ref_id { get; set; }
        public string ref_name_f { get; set; }
        public string ref_name_l { get; set; }
        public string ref_name_m { get; set; }
        public string ref_npi { get; set; }


        public string remote_batchid { get; set; }
        public string remote_claimid { get; set; }
        public string remote_fileid { get; set; }
        public string total_charge { get; set; }
        public string batchId { get; set; }
        public int relation { get; set; }
    }
    public class Charge
    {
        public string charge { get; set; }
        public string diag_ref { get; set; }
        public string from_date { get; set; }
        public string mod1 { get; set; }
        public string mod2 { get; set; }
        public string mod3 { get; set; }
        public string mod4 { get; set; }
        public string narrative { get; set; }
        public string ndc_code { get; set; }
        public string ndc_dosage { get; set; }
        public string ndc_measure { get; set; }
        public string place_of_service { get; set; }
        public string proc_code { get; set; }
        public string remote_chgid { get; set; }
        public string units { get; set; }
    }

    public class TriCharge
    {
        public string charge { get; set; }
        public string diag_ref { get; set; }
        public string from_date { get; set; }
        public string mod1 { get; set; }
        public string mod2 { get; set; }
        public string mod3 { get; set; }
        public string mod4 { get; set; }
        public string narrative { get; set; }
        public string ndc_code { get; set; }
        public string ndc_dosage { get; set; }
        public string ndc_measure { get; set; }
        public string place_of_service { get; set; }
        public string proc_code { get; set; }
        public string remote_chgid { get; set; }
        public string units { get; set; }
        public string adj_code_1 { get; set; }
        public string adj_code_2 { get; set; }
        public string adj_code_3 { get; set; }
        public string adj_code_4 { get; set; }
        public string adj_code_5 { get; set; }
        public string adj_code_6 { get; set; }
        public string adj_code_7 { get; set; }
        public string adj_code_8 { get; set; }

        public string adj_amt_1 { get; set; }
        public string adj_amt_2 { get; set; }
        public string adj_amt_3 { get; set; }
        public string adj_amt_4 { get; set; }
        public string adj_amt_5 { get; set; }
        public string adj_amt_6 { get; set; }
        public string adj_amt_7 { get; set; }
        public string adj_amt_8 { get; set; }

        public string adj_code_1_2 { get; set; }
        public string adj_code_2_2 { get; set; }
        public string adj_code_3_2 { get; set; }
        public string adj_code_4_2 { get; set; }
        public string adj_code_5_2 { get; set; }
        public string adj_code_6_2 { get; set; }
        public string adj_code_7_2 { get; set; }
        public string adj_code_8_2 { get; set; }

        public string adj_amt_1_2 { get; set; }
        public string adj_amt_2_2 { get; set; }
        public string adj_amt_3_2 { get; set; }
        public string adj_amt_4_2 { get; set; }
        public string adj_amt_5_2 { get; set; }
        public string adj_amt_6_2 { get; set; }
        public string adj_amt_7_2 { get; set; }
        public string adj_amt_8_2 { get; set; }
        public string primary_paid_amount_2 { get; set; }
        public string primary_allowed_amount { get; set; }
        public string primary_paid_date_2 { get; set; }
        public string primary_paid_amount { get; set; }
        public string primary_paid_date { get; set; }
        public string primary_paid_amount_2_1 { get; set; }


    }


    public class SecCharge
    {
        public string charge { get; set; }
        public string diag_ref { get; set; }
        public string from_date { get; set; }
        public string mod1 { get; set; }
        public string mod2 { get; set; }
        public string mod3 { get; set; }
        public string mod4 { get; set; }
        public string narrative { get; set; }
        public string ndc_code { get; set; }
        public string ndc_dosage { get; set; }
        public string ndc_measure { get; set; }
        public string place_of_service { get; set; }
        public string proc_code { get; set; }
        public string remote_chgid { get; set; }
        public string units { get; set; }
        public string adj_code_1 { get; set; }
        public string adj_code_2 { get; set; }
        public string adj_code_3 { get; set; }
        public string adj_code_4 { get; set; }
        public string adj_code_5 { get; set; }
        public string adj_code_6 { get; set; }
        public string adj_code_7 { get; set; }
        public string adj_code_8 { get; set; }

        public string adj_amt_1 { get; set; }
        public string adj_amt_2 { get; set; }
        public string adj_amt_3 { get; set; }
        public string adj_amt_4 { get; set; }
        public string adj_amt_5 { get; set; }
        public string adj_amt_6 { get; set; }
        public string adj_amt_7 { get; set; }
        public string adj_amt_8 { get; set; }
        public string primary_paid_amount { get; set; }
        public string primary_allowed_amount { get; set; }
        public string primary_paid_date { get; set; }




    }


    public class MultipleCharge
    {
        public string charge { get; set; }
        public string diag_ref { get; set; }
        public string from_date { get; set; }
        public string mod1 { get; set; }
        public string mod2 { get; set; }
        public string mod3 { get; set; }
        public string mod4 { get; set; }
        public string narrative { get; set; }
        public string ndc_code { get; set; }
        public string ndc_dosage { get; set; }
        public string ndc_measure { get; set; }
        public string place_of_service { get; set; }
        public string proc_code { get; set; }
        public string remote_chgid { get; set; }
        public string units { get; set; }
        public int CliamId { get; set; }

    }
}
