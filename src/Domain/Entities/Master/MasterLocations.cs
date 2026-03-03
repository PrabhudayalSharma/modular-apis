using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterLocations", Schema = "mst")]
    public class MasterLocations : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationID { get; set; }

        [MaxLength(50)]
        public string LocationName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
