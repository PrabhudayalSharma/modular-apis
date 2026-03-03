using System;
using System.Collections.Generic;

namespace App.Core.Models.Claims
{
    public class ClaimResponsesAndMessagesDto
    {
        public List<ClaimResponseRecordDto> ClaimResponses { get; set; }
        public List<ClaimResponseMessageRecordDto> ClaimResponseMessages { get; set; }
    }

    public class ClaimResponseRecordDto
    {
        public int ClaimResponseId { get; set; }
        public int last_responseid { get; set; }
        public string status { get; set; } = string.Empty;
        public string claimmd_id { get; set; } = string.Empty;
        public string claimid { get; set; }
        public string remote_claimid { get; set; }
        public DateTime response_time { get; set; }
        public string batchid { get; set; }
        public string sender_name { get; set; } = string.Empty;
        public string fileid { get; set; }
        public string ins_number { get; set; } = string.Empty;
        public string bill_taxid { get; set; } = string.Empty;
        public string bill_npi { get; set; } = string.Empty;
        public string fdos { get; set; } = string.Empty;
        public string filename { get; set; } = string.Empty;
        public string senderid { get; set; } = string.Empty;
        public string sender_icn { get; set; }
        public string pcn { get; set; }
        public string total_charge { get; set; } = string.Empty;
        public string payerid { get; set; } = string.Empty;
        public string InsuranceCompanyName { get; set; }
        public DateTime SubmittedDate { get; set; }
    }

    public class ClaimResponseMessageRecordDto
    {
        public int ClaimResponseMessageId { get; set; }
        public string claimmd_id { get; set; } = string.Empty;
        public string responseid { get; set; } = string.Empty;
        public string fields { get; set; }
        public string status { get; set; } = string.Empty;
        public string mesgid { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
        public DateTime response_time { get; set; }
    }
}
