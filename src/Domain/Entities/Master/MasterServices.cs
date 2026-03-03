using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterServices", Schema = "mst")]
    public class MasterServices : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ServiceId { get; set; }

        [MaxLength(50)]
        public string ServiceName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
