using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("RecurringAppointment", Schema = "pat")]
    public class RecurringAppointment : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecurringAppointmentId { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [Required]
        public int OrgMemberId { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public bool? IsApproved { get; set; }

        [MaxLength(200)]
        [Required]
        public string RecurringMessage { get; set; } = string.Empty;
        public DateTime? EndOnDate { get; set; }
        public bool? Indefinite { get; set; }
        public bool? IsOneDay { get; set; }
        public int? OnTheDay { get; set; }
        public int? OnTheFirst_Second { get; set; }
        public int? OnTheJan_Feb { get; set; }
        public int? OnTheMon_Tue { get; set; }

        [Required]
        public int RecurringScheduleId { get; set; }
        public int? RepeatEvery { get; set; }
        public string WeekDayNames { get; set; }
        public int? endoccurence { get; set; }
        public int? MaxNoOfAppt { get; set; }
    }
}
