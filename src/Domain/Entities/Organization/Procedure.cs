using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("Procedure", Schema = "org")]
    public class Procedure : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProcedureAppointmentId { get; set; }

        [MaxLength(100)]
        public string ProcedureId { get; set; }

        [MaxLength(50)]
        public string CPTCode { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string ServiceUnit { get; set; }
        public int? Fee { get; set; }
        public int? PlaceOfServiceId { get; set; }
        public int? DefaultApptDurationId { get; set; }
        public int? ColorAssignedId { get; set; }
        public bool? BillInsurance { get; set; }
        public bool? AddOnCharge { get; set; }
        public bool? AllowableVisit { get; set; }
        public bool? PatientReminder { get; set; }
        public bool? DefaultAsNextAppt { get; set; }
        public bool? TelehealthService { get; set; }
        public bool? LaboratoryService { get; set; }
        public bool? Inactive { get; set; }
        public int? ProgressNoteTypeId { get; set; }

        [MaxLength(200)]
        public string Modifier { get; set; }
        public int? OrganizationId { get; set; }
        public bool? NewVisitSpecialist { get; set; }
        public bool? NewVisitTherapist { get; set; }
        public bool? IsCancelNote { get; set; }
    }
}
