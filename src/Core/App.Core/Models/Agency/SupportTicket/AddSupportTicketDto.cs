namespace App.Core.Models.Agency.SupportTicket
{
    public class AddSupportTicketDto
    {
        public int? OrganizationId { get; set; }
        public string Subject { get; set; }
        public int? CategoryId { get; set; }
        public int? PriorityId { get; set; }
        public int? TypeId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Comment { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonEmail { get; set; }
        public string ContactPersonPhone { get; set; }
        public string[]? DocumentName { get; set; }
        public string[]? TicketDocumentUrl { get; set; }
    }
}
