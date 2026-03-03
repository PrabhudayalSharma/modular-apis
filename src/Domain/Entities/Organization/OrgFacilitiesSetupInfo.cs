using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgFacilitiesSetupInfo", Schema = "org")]
    public class OrgFacilitiesSetupInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgFacilitiesSetupId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required]
        public string PracticeName { get; set; } = string.Empty;
        public int? PracticeType { get; set; }

        [MaxLength(20)]
        [Required]
        public string TaxId { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string NPI2 { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string CLIAnumber { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Website { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string Fax { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string SecondaryPhone { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string City { get; set; } = string.Empty;

        [MaxLength(20)]
        public string State { get; set; }

        [MaxLength(100)]
        [Required]
        public string StreetAddress1 { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string StreetAddress2 { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string ZipCode { get; set; } = string.Empty;
    }
}
