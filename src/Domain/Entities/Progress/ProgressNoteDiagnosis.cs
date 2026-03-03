using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNoteDiagnosis", Schema = "prog")]
    public class ProgressNoteDiagnosis : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProgressNoteDiagnosisId { get; set; }
        public int? AssessmentId { get; set; }

        [Required]
        public DateTime DiagnosisDate { get; set; }
        public string DiagnosisCode { get; set; }
        public string Diagnosis { get; set; }

        [Required]
        public int BillingOrder { get; set; }
        public int? Status { get; set; }
        public int? Disease { get; set; }
        public string Plan { get; set; }
        public int? ProviderId { get; set; }
        public int? ClientId { get; set; }
    }
}
