namespace App.Core.Models.Agency.AuditLog
{
    public class AuditFilterDto
    {
        public string searchText { get; set; } = "";

        public string createdBy { get; set; } = "";

        public string patientName { get; set; } = "";

        public string actionName { get; set; } = "";

        public string fromDate { get; set; } = "";
        public string toDate { get; set; } = "";
        public int pageNumber { get; set; } = 1;

        public int pageSize { get; set; } = 10;

        public string sortColumn { get; set; } = "";

        public string sortOrder { get; set; } = "";

        public int roleID { get; set; } = 0;
        public int OrganizationId { get; set; } = 0;
    }
}
