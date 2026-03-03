using System;

namespace App.Core.Models.Agency.SupportTicket
{
    public class SupportTicketFilterDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }

        public int? OrganizationId { get; set; }
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;
        public int? categoryId { get; set; } = null;
        public int? ContactUserId { get; set; } = null;
        public int? Status { get; set; } = null;
    }
}
