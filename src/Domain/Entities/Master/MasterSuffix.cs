using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterSuffix", Schema = "mst")]
    public class MasterSuffix : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SuffixId { get; set; }

        [MaxLength(50)]
        public string SuffixName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
