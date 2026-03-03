using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency.SupportTicket
{
    public class TicketDetailsResponseDtos
    {
        public TicketDto ticketDto { get; set; }
        public List<TicketDocumentDto> ticketDocumentsDto { get; set; }
        public List<CommentDetailsDto> commentDocumentsDto { get; set; } = new List<CommentDetailsDto>();
    }

    public class TicketDocumentDto
    {
        public int SupportTicketDocumentId { get; set; }
        public string DocumentName { get; set; }
        public string TicketDocumentUrl { get; set; }
        public string DocumentSize { get; set; } = string.Empty;
    }

    public class TicketDto
    {
        public int SupportTicketId { get; set; }
        public int? OrganizationId { get; set; }
        public string? OrganizationName { get; set; }
        public string? OrganizationEmail { get; set; }
        public string? imageData { get; set; }
        public string? TicketNumber { get; set; }
        public string Subject { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
        public int? PriorityId { get; set; }
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public int? StatusId { get; set; }
        public int? TypeId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedOn { get; set; }
        public int SupportTicketActivityId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int SupportTicketContactPersonDetailsId { get; set; }
        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }
        public int? IsSuperAdmin { get; set; }
    }

    public class CommentDetailsDto
    {
        public SupportTicketCommentsDto supportTicketCommentsDto { get; set; }
        public List<SupportTicketCommentDocumentDto> supportTicketCommentDocumentDto { get; set; }
    }
    public class SupportTicketCommentsDto
    {
        public int SupportTicketCommentsId { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
    public class SupportTicketCommentDocumentDto
    {
        public int SupportTicketCommentDocumentId { get; set; }
        public string DocumentName { get; set; }
        public string TicketCommentDocumentUrl { get; set; }
        public string DocumentSize { get; set; } = string.Empty;
    }
}
