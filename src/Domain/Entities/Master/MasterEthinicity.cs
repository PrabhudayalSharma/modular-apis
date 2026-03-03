using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterEthinicity", Schema = "mst")]
    public class MasterEthinicity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EthinicityId { get; set; }

        [MaxLength(50)]
        [Required]
        public string EthinicityName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
