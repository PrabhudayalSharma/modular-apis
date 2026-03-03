using System;

namespace App.Core.Models.Agency.SupportTicket
{
    public class SupportTicketResponseDto
    {
        public int SupportTicketId { get; set; }
        public string? TicketNumber { get; set; }
        public string Category { get; set; } = string.Empty;
        public int OrganizationId { get; set; }
        public string? PriorityId { get; set; }
        public string? StatusId { get; set; }
        public bool IsRead { get; set; }
        public string? User { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? IsSuperAdmin { get; set; }
        public int TotalRecords { get; set; }
    }

    public class SupportTicketAccountDetailsDto
    {
        public int OrganizationId { get; set; }
        public string OrganizationAccountNumber { get; set; }
        public string Email { get; set; }
    }
}
