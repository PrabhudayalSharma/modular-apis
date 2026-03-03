using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization.GroupAssignment
{
    [Table("OrgGroupAttendanceSetting", Schema = "org")]
    public class OrgGroupAttendanceSetting : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GroupAttendanceSettingId { get; set; }
        public int GroupAssessmentId { get; set; }
        public string Label { get; set; } = string.Empty;
        public string SystemStatus { get; set; } = string.Empty;
        public int PrimaryCode { get; set; }
        public string CPTCode { get; set; }
        public int Charge { get; set; } = 0;
        public string Unit { get; set; } = string.Empty;
        public string ServiceUnit { get; set; } = string.Empty;
        public string Modifier { get; set; } = string.Empty;
        public int? AddOnCode { get; set; }
        public string? AddOnCPTCode { get; set; }
        public int AddOnCharge { get; set; } = 0;
        public string AddOnUnit { get; set; } = string.Empty;
        public string AddOnServiceUnit { get; set; } = string.Empty;
        public string AddOnModifier { get; set; } = string.Empty;
        public int? NoteTemplate { get; set; }

    }
}
