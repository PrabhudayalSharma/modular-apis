using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("ScreeningToolAnswers", Schema = "org")]
    public class ScreeningToolAnswers : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScreeningToolAnswerId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public int Answer { get; set; }

        [Required]
        public int Version { get; set; }

        [Required]
        public int TypeId { get; set; }

        [Required]
        public int ScreeningToolId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
