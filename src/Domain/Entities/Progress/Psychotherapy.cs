using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("Psychotherapy", Schema = "prog")]
    public class Psychotherapy : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PsychotherapyId { get; set; }

        [Required]
        public int MasterPsychotherapyId { get; set; }

        [Required]
        public int MasterModalityId { get; set; }

        [MaxLength(100)]
        public string Goal { get; set; }

        [MaxLength(100)]
        public string Focus { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
