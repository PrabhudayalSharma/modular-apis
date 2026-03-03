using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimResponse", Schema = "clm")]
    public class ClaimResponse : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimResponseId { get; set; }

        [Required]
        public int last_responseid { get; set; }

        [Required]
        public string status { get; set; } = string.Empty;

        [Required]
        public string claimmd_id { get; set; } = string.Empty;
        public string claimid { get; set; }
        public string remote_claimid { get; set; }

        [Required]
        public DateTime response_time { get; set; }
        public string batchid { get; set; }

        [Required]
        public string sender_name { get; set; } = string.Empty;
        public string fileid { get; set; }

        [Required]
        public string ins_number { get; set; } = string.Empty;

        [Required]
        public string bill_taxid { get; set; } = string.Empty;

        [Required]
        public string bill_npi { get; set; } = string.Empty;

        [Required]
        public string fdos { get; set; } = string.Empty;

        [Required]
        public string filename { get; set; } = string.Empty;

        [Required]
        public string senderid { get; set; } = string.Empty;
        public string sender_icn { get; set; }
        public string pcn { get; set; }

        [Required]
        public string total_charge { get; set; } = string.Empty;

        [Required]
        public string payerid { get; set; } = string.Empty;
    }
}
