using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterScreeningType", Schema = "mst")]
    public class MasterScreeningType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [MaxLength(255)]
        [Required]
        public string type_name { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
