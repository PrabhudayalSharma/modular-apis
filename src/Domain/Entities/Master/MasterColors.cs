using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterColors", Schema = "mst")]
    public class MasterColors : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ColorId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ColorCode { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
