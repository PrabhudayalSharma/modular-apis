using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterICDCode", Schema = "mst")]
    public class MasterICDCode : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ICDCodeId { get; set; }

        [MaxLength(50)]
        public string ICDCode { get; set; }

        [MaxLength(500)]
        public string ICDCodeDesc { get; set; }
        public int? OrganizationId { get; set; }
    }
}
