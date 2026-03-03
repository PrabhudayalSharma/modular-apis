namespace App.Core.Models.Agency.GroupAssignment
{
    public class GroupAssignmentRequestDto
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

    public class GroupAssignmentActiveDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = false;
    }
    public class GroupAssignmentFilterDto
    {
        public string GroupName { get; set; }
        public string GroupId { get; set; }
        public int ProviderId { get; set; }
        public int OrganizationId { get; set; }
        public int LocationId { get; set; }
        public bool? IsActive { get; set; } = null;
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; } = "Desc";
        //public int? PageIndex { get; set; }



    }
}
