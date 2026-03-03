using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimResponseMessage", Schema = "clm")]
    public class ClaimResponseMessage : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimResponseMessageId { get; set; }

        [MaxLength(255)]
        [Required]
        public string claimmd_id { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string responseid { get; set; } = string.Empty;

        [MaxLength(255)]
        public string fields { get; set; }

        [MaxLength(255)]
        [Required]
        public string status { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string mesgid { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string message { get; set; } = string.Empty;

        [Required]
        public DateTime response_time { get; set; }
    }
}
