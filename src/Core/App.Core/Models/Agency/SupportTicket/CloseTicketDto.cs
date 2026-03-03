using System;

namespace App.Core.Models.Agency.SupportTicket
{
    public class CloseTicketDto
    {
        public int SupportTicketId { get; set; }
        public string Comment { get; set; }
        public DateTime? CloseDate { get; set; }
        public int? StatusId { get; set; }
        public string Action { get; set; } //"Delete", "ReadStatus", "ChangeStatus"
    }

}
