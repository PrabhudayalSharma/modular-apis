using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class PaymentDetailsModel
    {
        public string? last_eraid { get; set; }
        public string? paid_date { get; set; }
        public string? prov_addr_1 { get; set; }
        public string? prov_state { get; set; }
        public string? payer_state { get; set; }
        public string? payer_companyid { get; set; }
        public string? prov_city { get; set; }
        public string? payer_addr_1 { get; set; }
        public string? prov_routing { get; set; }
        public string? payer_routing { get; set; }
        public string? payer_city { get; set; }
        public string? eraid { get; set; }
        public string? payment_format { get; set; }
        public string? payer_name { get; set; }
        public string? prov_taxid { get; set; }
        public List<ERAClaimModel>? claim { get; set; }
        public string? paid_amount { get; set; }
        public string? prov_account { get; set; }
        public string? payer_account { get; set; }
        public string? prov_zip { get; set; }
        public string? payment_method { get; set; }
        public string? prov_name { get; set; }
        public string? payer_zip { get; set; }
        public string? prov_npi { get; set; }
        public string? payerid { get; set; }
        public string? check_number { get; set; }
    }



    public class ERAAdjustmentModel
    {
        public string? amount { get; set; }
        public string? group { get; set; }
        public string? code { get; set; }
    }

    public class ERAChargeModel
    {
        public string? chgid { get; set; }
        public string? mod4 { get; set; }
        public string? from_dos { get; set; }
        public List<ERAAdjustmentModel>? adjustment { get; set; }
        public string? paid { get; set; }
        public string? allowed { get; set; }
        public string? proc_code { get; set; }
        public string? charge { get; set; }
        public string? thru_dos { get; set; }
        public string? mod1 { get; set; }
        public string? mod3 { get; set; }
        public string? mod2 { get; set; }
        public string? units { get; set; }
    }

    public class ERAClaimModel
    {
        public string? from_dos { get; set; }
        public string? pat_name_f { get; set; }
        public string? ins_name_l { get; set; }
        public string? total_paid { get; set; }
        public string? thru_dos { get; set; }
        public object? crossover_carrier { get; set; }
        public string? status_code { get; set; }
        public string? pat_name_l { get; set; }
        public string? payer_icn { get; set; }
        public string? ins_number { get; set; }
        public string? ins_name_f { get; set; }
        public object? crossover_id { get; set; }
        public List<ERAChargeModel>? charge { get; set; }
        public string? pcn { get; set; }
        public string? prov_npi { get; set; }
        public string? total_charge { get; set; }
    }



}
