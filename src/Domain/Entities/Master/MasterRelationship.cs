using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterRelationship", Schema = "mst")]
    public class MasterRelationship : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RelationshipID { get; set; }

        [MaxLength(50)]
        [Required]
        public string RelationshipName { get; set; } = string.Empty;

        [Required]
        public int RelationshipType { get; set; }
        public int? OrganizationId { get; set; }
    }
}
