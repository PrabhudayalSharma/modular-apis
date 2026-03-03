using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("PracticeAssignment", Schema = "pat")]
    public class PracticeAssignment : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PracticeAssignmentId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? PrescribingClinicianId { get; set; }
        public int? TherapistId { get; set; }
        public int? PrimaryLocationId { get; set; }

        [MaxLength(100)]
        public string PrimaryDiagnosis { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
