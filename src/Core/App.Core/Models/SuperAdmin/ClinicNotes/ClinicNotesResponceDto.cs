using System;

namespace App.Core.Models.SuperAdmin.ClinicNotes
{
    public class ClinicNotesResponceDto
    {
        public int ClinicNotesId { get; set; }
        public int SuperAdminLoginId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int OrganizationId { get; set; }
        public string ClinicNotestTitle { get; set; }
        public string ClinicNotestDetails { get; set; }
    }
}
