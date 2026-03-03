using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterCountries", Schema = "mst")]
    public class MasterCountries : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CountryID { get; set; }

        [MaxLength(50)]
        public string CountryName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
