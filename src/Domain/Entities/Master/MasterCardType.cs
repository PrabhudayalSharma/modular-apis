using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterCardType", Schema = "mst")]
    public class MasterCardType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CardTypeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string CardTypeName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
