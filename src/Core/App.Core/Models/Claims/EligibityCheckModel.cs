using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class EligibityCheckModel
    {
        public Elig elig { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Benefit
    {
        public List<object> entity_state { get; set; }
        public string insurance_type_description { get; set; }
        public string insurance_type_code { get; set; }
        public string date_of_last_update { get; set; }
        public List<object> entity_zip { get; set; }
        public List<object> entity_addr_1 { get; set; }
        public List<object> entity_code { get; set; }
        public string benefit_code { get; set; }
        public string benefit_coverage_description { get; set; }
        public string benefit_notes { get; set; }
        public List<object> entity_city { get; set; }
        public string insurance_plan { get; set; }
        public List<object> entity_description { get; set; }
        public List<object> entity_name { get; set; }
        public string benefit_coverage_code { get; set; }
        public string benefit_description { get; set; }
        public string benefit_amount { get; set; }
        public string benefit_level_code { get; set; }
        public string benefit_period_code { get; set; }
        public string inplan_network { get; set; }
        public string benefit_level_description { get; set; }
        public string benefit_period_description { get; set; }
    }

    public class Elig
    {
        public string ins_addr_1 { get; set; }
        public string ins_state { get; set; }
        public string ins_name_l { get; set; }
        public List<Benefit> benefit { get; set; }
        public string plan_number { get; set; }
        public string group_number { get; set; }
        public string plan_begin_date { get; set; }
        public string ins_zip { get; set; }
        public string ins_dob { get; set; }
        public string ins_number { get; set; }
        public string elig_result_time { get; set; }
        public string ins_name_f { get; set; }
        public string ins_sex { get; set; }
        public string ins_city { get; set; }
        public string eligid { get; set; }
        public string elig_result_date { get; set; }
    }

    public class EligibityPatientDetail
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NPI { get; set; }
        public string ProviderLastName { get; set; }
        public string ProviderFirstName { get; set; }
        public string CarrierPayerID { get; set; }
        public string GroupOrPolicyNo { get; set; }
    }
}
