using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("Labs", Schema = "prog")]
    public class Labs : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LabsId { get; set; }
        public int? AssessmentId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public int TestTypeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string LabName { get; set; } = string.Empty;

        [Required]
        public int ProviderId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public bool? IsOrderedToday { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
