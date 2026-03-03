using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterPronouns", Schema = "mst")]
    public class MasterPronouns : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PronounsId { get; set; }

        [MaxLength(50)]
        public string PronounsName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
