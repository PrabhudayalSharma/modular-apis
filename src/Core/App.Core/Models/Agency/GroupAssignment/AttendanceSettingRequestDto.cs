namespace App.Core.Models.Agency.GroupAssignment
{

    public class AttendanceSettingRequestDto
    {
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
        public int? totalRecords { get; set; }
    }

    public class AttendanceSettingResponseDto
    {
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
        public string AddOnCPTCode { get; set; }
        public int AddOnCharge { get; set; } = 0;
        public string AddOnUnit { get; set; } = string.Empty;
        public string AddOnServiceUnit { get; set; } = string.Empty;
        public string AddOnModifier { get; set; } = string.Empty;
        public int? NoteTemplate { get; set; }
        public string NoteTemplateString { get; set; }
        public bool? IsActive { get; set; }
        public int TotalRecords { get; set; }
    }

    public class ActiveInactiveDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = false;
    }

}
