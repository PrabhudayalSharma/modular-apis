using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgFacilitySetupLocations", Schema = "org")]
    public class OrgFacilitySetupLocations : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgFacilitySetupLocationsId { get; set; }

        [Required]
        public int OrgFacilitiesSetupId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(100)]
        public string StreetAddress2 { get; set; }

        [MaxLength(20)]
        public string ZipCode { get; set; }

        [MaxLength(20)]
        public string State { get; set; }

        [MaxLength(20)]
        public string City { get; set; }

        [MaxLength(100)]
        public string TimeZone { get; set; }
        public int? TimeZoneId { get; set; }

        [MaxLength(20)]
        public string CliANumber { get; set; }

        [MaxLength(50)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Fax { get; set; }

        [MaxLength(20)]
        public string Npi2 { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(20)]
        public string SecondaryPhone { get; set; }

        [MaxLength(20)]
        public string TaxId { get; set; }

        [MaxLength(20)]
        public string PayToCity { get; set; }
        public string PayToState { get; set; }

        [MaxLength(100)]
        public string PayToStreetAddress1 { get; set; }

        [MaxLength(100)]
        public string PayToStreetAddress2 { get; set; }

        [MaxLength(20)]
        public string PayToZipCode { get; set; }

        [MaxLength(100)]
        public string StreetAddress1 { get; set; }
        public string Website { get; set; }

        [MaxLength(100)]
        public string LocationName { get; set; }

        [MaxLength(50)]
        public string EndTime { get; set; }

        [MaxLength(50)]
        public string StartTime { get; set; }
    }
}
