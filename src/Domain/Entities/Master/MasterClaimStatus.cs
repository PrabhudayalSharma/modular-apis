using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterClaimStatus", Schema = "mst")]
    public class MasterClaimStatus : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterClaimStatusId { get; set; }

        [MaxLength(50)]
        [Required]
        public string StatusName { get; set; } = string.Empty;
    }
}
