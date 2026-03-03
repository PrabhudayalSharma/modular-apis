using System;

namespace App.Core.Models.Agency.Procedures
{

    public class ProcedureRequestDto
    {
        public int ProcedureAppointmentId { get; set; }
        public int? OrganizationId { get; set; }
        public string? ProcedureId { get; set; }
        public string? CPTCode { get; set; }
        public string? Description { get; set; }
        public string? ServiceUnit { get; set; }
        public string? Modifier { get; set; }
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
        public bool? NewVisitSpecialist { get; set; }
        public bool? NewVisitTherapist { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? ProgressNoteTypeId { get; set; }

        public bool? Inactive { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsCancelNote { get; set; }

    }
}
