using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("BatchClaims", Schema = "clm")]
    public class BatchClaims : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BatchClaimId { get; set; }

        [Required]
        public DateTime SentDate { get; set; }

        [Required]
        public int NoOfClaims { get; set; }

        [MaxLength(255)]
        [Required]
        public string FileName { get; set; } = string.Empty;

        [ForeignKey("ClearingHouse_ClearingHouseId")]
        public int? ClearingHouseId { get; set; }
        public int? OrganizationId { get; set; }

        public ClearingHouse ClearingHouse_ClearingHouseId { get; set; }
    }
}
