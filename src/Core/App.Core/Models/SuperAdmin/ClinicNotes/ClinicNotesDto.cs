namespace App.Core.Models.SuperAdmin.ClinicNotes
{
    public class ClinicNotesDto
    {
        public int ClinicNotesId { get; set; }
        public int SuperAdminLoginId { get; set; }
        public int OrganizationId { get; set; }
        public string ClinicNotestTitle { get; set; }
        public string ClinicNotestDetails { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string Action { get; set; }
    }
}
