using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("AdjustmentsForClaim", Schema = "clm")]
    public class AdjustmentsForClaim : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AdjustmentsForClaimId { get; set; }

        [Required]
        public DateTime AdjustmentDate { get; set; }

        [Required]
        public int AddjustmentReasonId { get; set; }

        [Required]
        public int AdjustmentTypeId { get; set; }

        [Required]
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public int? ClaimServiceLineId { get; set; }
    }
}
