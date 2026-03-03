using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("SubmittedClaimInsuranceInfo", Schema = "clm")]
    public class SubmittedClaimInsuranceInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubmittedClaimInsuranceInfoId { get; set; }

        [ForeignKey("ClaimInsuranceInfo_ClaimInsuranceInfoId")]
        public int? ClaimInsuranceInfoId { get; set; }

        [ForeignKey("SubmittedClaims_SubmittedClaimId")]
        public int? SubmittedClaimId { get; set; }

        [MaxLength(100)]
        public string InsuranceCompanyName { get; set; }

        [MaxLength(100)]
        public string InsuranceCompanyAddress { get; set; }

        [MaxLength(100)]
        public string InsuranceID { get; set; }
        public DateTime? InsuranceEndDate { get; set; }
        public DateTime? InsuranceIssueDate { get; set; }

        [MaxLength(50)]
        [Required]
        public string InsuranceGroupName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string InsurancePlanName { get; set; } = string.Empty;

        [Required]
        public string InsuranceIdNumber { get; set; } = string.Empty;

        [Required]
        public string PrimaryInsuranceNotes { get; set; } = string.Empty;
        public bool? IsAndInsuredPersonSame { get; set; }

        [Required]
        public int InsuranceTypeId { get; set; }
        public decimal? Copay { get; set; }
        public decimal? Coinsurance { get; set; }
        public bool? Deductible { get; set; }

        [Required]
        public int InsuranceCompanyId { get; set; }

        public ClaimInsuranceInfo ClaimInsuranceInfo_ClaimInsuranceInfoId { get; set; }
        public SubmittedClaims SubmittedClaims_SubmittedClaimId { get; set; }
    }
}
