using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimInsuranceInfo", Schema = "clm")]
    public class ClaimInsuranceInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimInsuranceInfoId { get; set; }

        [ForeignKey("ClientInsuranceAndSubscriberInfo_PatientInsuranceId")]
        public int? PatientInsuranceId { get; set; }

        [ForeignKey("Claims_ClaimId")]
        public int? ClaimId { get; set; }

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
        public DateTime? LastSubmittedOn { get; set; }

        public Claims Claims_ClaimId { get; set; }
        public ClientInsuranceAndSubscriberInfo ClientInsuranceAndSubscriberInfo_PatientInsuranceId { get; set; }
    }
}
