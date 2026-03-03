using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("ScreeningToolInfo", Schema = "org")]
    public class ScreeningToolInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScreeningToolId { get; set; }

        [Required]
        public int TypeId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public int? Score { get; set; }

        [Required]
        public int AssignedToId { get; set; }
        public int? ProviderId { get; set; }
        public int? Version { get; set; }

        [Required]
        public bool IsComplete { get; set; }
        public string Result { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
