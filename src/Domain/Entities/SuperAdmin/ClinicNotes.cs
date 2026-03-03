using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("ClinicNotes", Schema = "dbo")]
    public class ClinicNotes : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClinicNotesId { get; set; }

        [Required]
        public int SuperAdminLoginId { get; set; }

        [ForeignKey("Organizations_OrganizationId")]
        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public string ClinicNotestTitle { get; set; } = string.Empty;

        [Required]
        public string ClinicNotestDetails { get; set; } = string.Empty;

        public Organizations Organizations_OrganizationId { get; set; }
    }
}
