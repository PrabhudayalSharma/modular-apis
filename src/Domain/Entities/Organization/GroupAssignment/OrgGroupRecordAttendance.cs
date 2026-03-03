using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization.GroupAssignment
{
    [Table("OrgGroupRecordAttendance", Schema = "org")]
    public class OrgGroupRecordAttendance : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GroupRecordAttendanceId { get; set; }
        public int ClientId { get; set; }
        public int? AttendanceStatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int GroupAssignmentId { get; set; }
        public int? AppointmentId { get; set; }

        //for insurance 
        public string? CPTCode { get; set; }
        public int? Charge { get; set; } = 0;
        public string? Unit { get; set; } = string.Empty;
        public string? ServiceUnit { get; set; } = string.Empty;
        public string? Modifier { get; set; } = string.Empty;
        public string? AddOnCPTCode { get; set; }
        public int? AddOnCharge { get; set; } = 0;
        public string? AddOnUnit { get; set; } = string.Empty;
        public string? AddOnServiceUnit { get; set; } = string.Empty;
        public string? AddOnModifier { get; set; } = string.Empty;

    }
}
