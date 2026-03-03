using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicket", Schema = "spt")]
    public class SupportTicket : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketId { get; set; }
        public int? OrganizationId { get; set; }

        [MaxLength(20)]
        public string TicketNumber { get; set; }

        [MaxLength(200)]
        [Required]
        public string Subject { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
        public int? PriorityId { get; set; }
        public int? StatusId { get; set; }
        public int? TypeId { get; set; }

        [Required]
        public bool IsRead { get; set; }
        public DateTime? CloseDate { get; set; }

        [Required]
        public string Comment { get; set; } = string.Empty;
        public string ContactPersonName { get; set; }
        public string ContactPersonEmail { get; set; }
        public string ContactPersonPhone { get; set; }
        public int? IsSuperAdmin { get; set; }
    }
}
