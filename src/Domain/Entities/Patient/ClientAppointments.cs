using Domain.Common;
using Domain.Entities.Organization;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientAppointments", Schema = "pat")]
    public class ClientAppointments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? StartTime { get; set; }

        [Required]
        public int LocationID { get; set; }
        public int? AppointmentTypeId { get; set; }

        [ForeignKey("OrgMemberInfo_OrgMemberId")]
        public int? OrgMemberId { get; set; }

        [MaxLength(200)]
        public string Notes { get; set; }
        public int? ColorID { get; set; }
        public int? StatusId { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal? Fees { get; set; }
        public bool? isNonPatient { get; set; }
        public string ChooseRoom { get; set; }
        public string ModifierId { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public int? RecurringAppointmentId { get; set; }
        public bool? isRecurring { get; set; }

        [MaxLength(200)]
        public string ServiceUnit { get; set; }

        [Required]
        public bool isSentReminderMail { get; set; }

        [Required]
        public bool isSentSMS { get; set; }

        [Required]
        public bool isPrimeToBill { get; set; }
        public bool? isPaynow { get; set; }
        public int? ClaimsCPTId { get; set; }
        public bool? isCheckIn { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public bool? isResendLink { get; set; }
        public int? GroupId { get; set; }
        public bool? IsGroupAppointment { get; set; }
        public bool? IsReschedule { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public OrgMemberInfo OrgMemberInfo_OrgMemberId { get; set; }
    }
}
