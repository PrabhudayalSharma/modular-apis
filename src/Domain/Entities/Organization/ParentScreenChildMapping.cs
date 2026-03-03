using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("ParentScreenChildMapping", Schema = "org")]
    public class ParentScreenChildMapping : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MappingId { get; set; }

        [MaxLength(50)]
        public string ParentNavigationLink { get; set; }

        [MaxLength(50)]
        public string ChildNavigationLink { get; set; }
    }
}
