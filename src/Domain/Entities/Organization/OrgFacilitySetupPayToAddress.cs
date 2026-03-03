using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgFacilitySetupPayToAddress", Schema = "org")]
    public class OrgFacilitySetupPayToAddress : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PayToAddressId { get; set; }

        [ForeignKey("OrgFacilitiesSetupInfo_OrgFacilitiesSetupId")]
        public int? OrgFacilitiesSetupId { get; set; }

        [MaxLength(100)]
        [Required]
        public string StreetAddress2 { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string ZipCode { get; set; } = string.Empty;

        [MaxLength(20)]
        public string State { get; set; }

        [MaxLength(20)]
        [Required]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string TimeZone { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }

        [MaxLength(100)]
        [Required]
        public string StreetAddress1 { get; set; } = string.Empty;

        public OrgFacilitiesSetupInfo OrgFacilitiesSetupInfo_OrgFacilitiesSetupId { get; set; }
    }
}
