using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterMaritalStatus", Schema = "mst")]
    public class MasterMaritalStatus : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaritalStatusId { get; set; }

        [MaxLength(50)]
        [Required]
        public string MaritalStatusName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
