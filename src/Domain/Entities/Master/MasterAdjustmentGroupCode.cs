using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterAdjustmentGroupCode", Schema = "mst")]
    public class MasterAdjustmentGroupCode : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterAdjustmentGroupCodeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string GroupCode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string ReasonCode { get; set; }

        [Required]
        public string CodeDescription { get; set; } = string.Empty;
    }
}
