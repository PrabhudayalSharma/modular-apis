using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("Benefits", Schema = "clm")]
    public class Benefits : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BenefitsId { get; set; }

        [MaxLength(255)]
        public string Insurance_type_description { get; set; }

        [MaxLength(50)]
        public string Insurance_type_code { get; set; }

        [MaxLength(50)]
        public string Date_of_last_update { get; set; }

        [MaxLength(50)]
        public string Benefit_code { get; set; }

        [MaxLength(255)]
        public string Benefit_coverage_description { get; set; }

        [MaxLength(255)]
        public string Benefit_notes { get; set; }
        public string Insurance_plan { get; set; }
        public string Benefit_coverage_code { get; set; }

        [MaxLength(255)]
        public string Benefit_description { get; set; }

        [MaxLength(50)]
        public string Benefit_amount { get; set; }

        [MaxLength(50)]
        public string Benefit_level_code { get; set; }

        [MaxLength(50)]
        public string Benefit_period_code { get; set; }

        [MaxLength(255)]
        public string Inplan_network { get; set; }

        [MaxLength(255)]
        public string Benefit_level_description { get; set; }

        [MaxLength(255)]
        public string Benefit_period_description { get; set; }

        [ForeignKey("EligibilityCheck_EligibilityCheckId")]
        [Required]
        public int EligibilityCheckId { get; set; }

        public EligibilityCheck EligibilityCheck_EligibilityCheckId { get; set; }
    }
}
