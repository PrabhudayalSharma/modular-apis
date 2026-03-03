using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("SubmittedClaims", Schema = "clm")]
    public class SubmittedClaims : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubmittedClaimId { get; set; }

        [ForeignKey("BatchClaims_BatchClaimId")]
        public int? BatchClaimId { get; set; }

        [ForeignKey("Claims_ClaimId")]
        public int? ClaimId { get; set; }

        [ForeignKey("ClientInsuranceAndSubscriberInfo_PatientInsuranceId")]
        public int? PatientInsuranceId { get; set; }
        public string PatNameForIns { get; set; }
        public int? InsuranceTypeId { get; set; }

        public BatchClaims BatchClaims_BatchClaimId { get; set; }
        public Claims Claims_ClaimId { get; set; }
        public ClientInsuranceAndSubscriberInfo ClientInsuranceAndSubscriberInfo_PatientInsuranceId { get; set; }
    }
}
