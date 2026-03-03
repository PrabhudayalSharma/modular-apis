using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNoteMedication", Schema = "prog")]
    public class ProgressNoteMedication : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProgressNoteMedicationId { get; set; }
        public int? AssessmentId { get; set; }

        [MaxLength(50)]
        [Required]
        public string MedicineName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string MedicineStrength { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Directions { get; set; } = string.Empty;

        [Required]
        public DateTime LastOrderDate { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int Refills { get; set; }

        [Required]
        public int StatusId { get; set; }
        public int? PharmacyId { get; set; }
        public int? ClientId { get; set; }
    }
}
