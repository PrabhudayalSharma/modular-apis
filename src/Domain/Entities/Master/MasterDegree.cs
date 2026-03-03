using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterDegree", Schema = "mst")]
    public class MasterDegree : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterDegreeId { get; set; }

        [MaxLength(50)]
        public string DegreeName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
