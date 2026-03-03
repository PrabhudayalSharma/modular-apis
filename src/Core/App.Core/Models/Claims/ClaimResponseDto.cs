using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class ClaimResponseDto
    {
        public string status { get; set; }

        public string claimmd_id { get; set; }

        public string claimid { get; set; }

        public string remote_claimid { get; set; }

        public string response_time { get; set; }

        public string batchid { get; set; }

        public string sender_name { get; set; }

        public List<ClaimResponseMessageVM> messages { get; set; }

        public string fileid { get; set; }

        public string ins_number { get; set; }

        public string bill_taxid { get; set; }

        public string bill_npi { get; set; }

        public string fdos { get; set; }

        public string filename { get; set; }

        public string senderid { get; set; }

        public string sender_icn { get; set; }

        public string pcn { get; set; }

        public string total_charge { get; set; }

        public string payerid { get; set; }

    }

    public class ClaimResponseMessageVM
    {
        public int responseid { get; set; }

        public string fields { get; set; }

        public string status { get; set; }

        public string mesgid { get; set; }

        public string message { get; set; }

    }

    public class ClaimResponseRoot
    {
        public int last_responseid { get; set; }

        public List<ClaimResponseDto> claim { get; set; }

    }
}
