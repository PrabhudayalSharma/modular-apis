using System;

namespace App.Core.Models.Agency.Appointment
{
    public class LastAndUpcomingApptDto
    {
        public int AppointmentId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int ClientId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Notes { get; set; }
        public int? OrgMemberId { get; set; }
        public bool? isNonPatient { get; set; }
        public int? LocationID { get; set; }
        public string PatientName { get; set; }
        public string? PatientProfileImg { get; set; }
        public bool? IsRecurring { get; set; }
        public bool IsLastAppointment { get; set; }
        public bool IsUpcomingAppointment { get; set; }
        public string StaffName { get; set; }
        public string? ProviderProfileImg { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }
        public string? ColorID { get; set; }
        public string? ChooseRoom { get; set; }
        public int? ModifierId { get; set; }
        public int? ServiceUnit { get; set; }
        public int? StatusId { get; set; }
        public decimal? Fees { get; set; }
        public int? RecurringAppointmentId { get; set; }
    }
}
