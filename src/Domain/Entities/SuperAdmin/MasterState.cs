using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("MasterState", Schema = "dbo")]
    public class MasterState : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StateId { get; set; }

        [MaxLength(50)]
        public string StateName { get; set; }

        [ForeignKey("MasterCountries_CountryID")]
        public int? CountryID { get; set; }
        public int? OrganizationId { get; set; }

        [MaxLength(10)]
        public string StateShortName { get; set; }

        public MasterCountries MasterCountries_CountryID { get; set; }
    }
}
