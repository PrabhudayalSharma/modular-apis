using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterPrescribeClinician", Schema = "mst")]
    public class MasterPrescribeClinician : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PrescribeClinicionID { get; set; }

        [MaxLength(50)]
        [Required]
        public string PrescribeClinicionName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
