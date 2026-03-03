using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgThirdPartyConfiguration", Schema = "org")]
    public class OrgThirdPartyConfiguration : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ThirdPartyConfigurationId { get; set; }

        [MaxLength(200)]
        public string ThirdPartyKey { get; set; }

        [MaxLength(200)]
        public string Key { get; set; }
        public string value { get; set; }
        public int? OrganizationId { get; set; }
    }
}
