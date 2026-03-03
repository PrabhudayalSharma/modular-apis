using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("RelationShipHistory", Schema = "pat")]
    public class RelationShipHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RelationShipHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [MaxLength(200)]
        public string MaterialStatus { get; set; } = string.Empty;

        [Required]
        public string NumberOfChildren { get; set; } = string.Empty;

        [Required]
        public string CurrentLiving { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
