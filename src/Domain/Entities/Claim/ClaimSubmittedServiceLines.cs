using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimSubmittedServiceLines", Schema = "clm")]
    public class ClaimSubmittedServiceLines : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimSubmittedServiceLineId { get; set; }

        [ForeignKey("ClaimServiceLine_ClaimServiceLineId")]
        [Required]
        public int ClaimServiceLineId { get; set; }

        [ForeignKey("SubmittedClaims_SubmittedClaimId")]
        [Required]
        public int SubmittedClaimId { get; set; }

        [Required]
        public decimal AmountCharged { get; set; }

        [Required]
        public int ServiceUnit { get; set; }

        [Required]
        public string ServiceCode { get; set; } = string.Empty;
        public string Modifier1 { get; set; }
        public string Modifier2 { get; set; }
        public string Modifier3 { get; set; }
        public string Modifier4 { get; set; }
        public string AuthorizationNumber { get; set; }
        public string DiagnosisCodePointer1 { get; set; }
        public string DiagnosisCodePointer2 { get; set; }
        public string DiagnosisCodePointer3 { get; set; }
        public string DiagnosisCodePointer4 { get; set; }

        [Required]
        public string PlaceOfService { get; set; } = string.Empty;

        public ClaimServiceLine ClaimServiceLine_ClaimServiceLineId { get; set; }
        public SubmittedClaims SubmittedClaims_SubmittedClaimId { get; set; }
    }
}
