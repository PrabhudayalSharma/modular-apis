using System;

namespace App.Core.Models.Patient.BookAppointment
{
    public class AgencyClientAppointmentDto
    {
        public int? ClientId { get; set; }
        public int OrgnizationId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime? StartDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int LocationID { get; set; }
        public int? PatientId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int? ClaimsCPTId { get; set; }
        public int? StaffId { get; set; }
        public string? Notes { get; set; }
        public int? ColorID { get; set; }
        public int? statusId { get; set; }
        public bool? isNonPatient { get; set; }
        public Decimal? Fees { get; set; }
        public bool isTimeChanged { get; set; }
        public string? ModifierId { get; set; }
        public string? ChooseRoom { get; set; }
        public string offset { get; set; }
        public string? ServiceUnit { get; set; }
        public bool? isPaynow { get; set; }
        public string? email { get; set; }

    }

    public class NewVisitFee
    {
        public int ProcedureAppointmentId { get; set; }
        public decimal? Fee { get; set; }
        public int? ColorAssignedId { get; set; }
        public string? ServiceUnit { get; set; }
        public string? Modifier { get; set; }

    }
}
