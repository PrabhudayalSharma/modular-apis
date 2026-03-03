using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterPlaceOfService", Schema = "mst")]
    public class MasterPlaceOfService : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlaceOfServiceId { get; set; }

        [MaxLength(200)]
        [Required]
        public string PlaceOfServiceName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
        public int? PlaceOfServiceCode { get; set; }

        [MaxLength(255)]
        public string PlaceCode { get; set; }
    }
}
