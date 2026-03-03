using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterCity", Schema = "mst")]
    public class MasterCity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CityId { get; set; }

        [MaxLength(50)]
        public string CityName { get; set; }
        public int? StateID { get; set; }

        [ForeignKey("MasterState_MasterStateStateId")]
        public int? MasterStateStateId { get; set; }
        public int? OrganizationId { get; set; }

        public MasterState MasterState_MasterStateStateId { get; set; }
    }
}
