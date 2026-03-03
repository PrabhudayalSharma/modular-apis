using System;

namespace App.Core.Models.Agency.GroupAssignment
{
    public class EnrollmentRequestDto
    {
        public int GroupId { get; set; }
        public string? ClientIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int id { get; set; }
    }
    public class EnrollementResponseDto
    {
        public int PatientGroupEnrollmentId { get; set; }
        public int clientId { get; set; }
        public int TotalRecords { get; set; }
        public string Mrn { get; set; }
        public string PatientName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }

    public class EnrollmentActiveDto
    {
        public int GroupId { get; set; }
        public int ClientId { get; set; }
        public int EnrollmentId { get; set; }

    }

    public sealed class EnrollmentFilterDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumn { get; set; }
        public string SortOrder { get; set; } = "ASC";
        public string SearchText { get; set; }
        public int GroupId { get; set; }
        public int type { get; set; } = 3;

    }
}
