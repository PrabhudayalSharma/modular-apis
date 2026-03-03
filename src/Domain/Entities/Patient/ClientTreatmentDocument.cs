using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientTreatmentDocument", Schema = "pat")]
    public class ClientTreatmentDocument : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientDocId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int OrgMemberUserId { get; set; }
        public int? DocumentTypeId { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }

        [MaxLength(200)]
        [Required]
        public string DocumentDescription { get; set; } = string.Empty;

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
