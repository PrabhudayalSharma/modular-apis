using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterPaymentTypes", Schema = "mst")]
    public class MasterPaymentTypes : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterPaymentTypeId { get; set; }

        [MaxLength(100)]
        [Required]
        public string PaymentType { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Key { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }

        [MaxLength(255)]
        [Required]
        public string AssociatedEntity { get; set; } = string.Empty;
    }
}
