using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterRace", Schema = "mst")]
    public class MasterRace : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RaceId { get; set; }

        [MaxLength(50)]
        [Required]
        public string RaceName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
