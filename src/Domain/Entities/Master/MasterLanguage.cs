using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterLanguage", Schema = "mst")]
    public class MasterLanguage : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LanguageId { get; set; }

        [MaxLength(50)]
        public string LanguageName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
