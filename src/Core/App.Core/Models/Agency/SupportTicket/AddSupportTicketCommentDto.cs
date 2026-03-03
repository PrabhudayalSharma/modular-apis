namespace App.Core.Models.Agency.SupportTicket
{
    public class AddSupportTicketCommentDto
    {
        public int? SupportTicketId { get; set; }
        public int SuperAdminLoginId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string[]? DocumentName { get; set; }
        public string[]? TicketCommentDocumentUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
