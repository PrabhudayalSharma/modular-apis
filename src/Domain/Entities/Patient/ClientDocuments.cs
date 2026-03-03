using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientDocuments", Schema = "pat")]
    public class ClientDocuments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientDocId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? DocumentTypeId { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }

        [MaxLength(100)]
        [Required]
        public string DocumentTitle { get; set; } = string.Empty;

        [Required]
        public string DocumentFrontImageUrl { get; set; } = string.Empty;

        [Required]
        public int OrgMemberUserId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
