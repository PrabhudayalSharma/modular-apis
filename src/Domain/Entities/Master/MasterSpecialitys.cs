using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterSpecialitys", Schema = "mst")]
    public class MasterSpecialitys : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SpecialityID { get; set; }

        [MaxLength(50)]
        public string SpecialityName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
