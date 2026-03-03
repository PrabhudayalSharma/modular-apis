namespace App.Core.Models.Agency.GroupAssignment
{
    public class GroupAssignmentResponse
    {
        public int GroupAssignmentId { get; set; }
        public string? GroupId { get; set; }
        public string? GroupName { get; set; }
        public int? PrimaryProviderId { get; set; }
        public int? SeconderyProviderId { get; set; }
        public string? CPTCode { get; set; }
        public int? MIN { get; set; }
        public int? MAX { get; set; }
        public int? ApptDuration { get; set; }
        public int? LocationId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public int? OrganizationId { get; set; }

        public string ClientIds { get; set; }
    }
    public class GroupAssignmentResponseDto
    {
        public int GroupAssignmentId { get; set; }
        public string? GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? PrimaryProvider { get; set; }
        public int? MIN { get; set; }
        public int? MAX { get; set; }
        public int? ApptDuration { get; set; }
        public string LocationName { get; set; }
        public int Enrollment { get; set; } = 0;
        public bool IsActive { get; set; } = false;
        public int TotalRecords { get; set; }

    }
}
