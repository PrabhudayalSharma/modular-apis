using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterGender", Schema = "mst")]
    public class MasterGender : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenderId { get; set; }

        [MaxLength(50)]
        public string GenderName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
