using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterReferalSource", Schema = "mst")]
    public class MasterReferalSource : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReferalSourceID { get; set; }

        [MaxLength(50)]
        [Required]
        public string ReferalSourceName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
