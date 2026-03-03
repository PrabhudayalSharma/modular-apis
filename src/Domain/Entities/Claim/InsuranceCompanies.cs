using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("InsuranceCompanies", Schema = "clm")]
    public class InsuranceCompanies : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InsuranceCompanyId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int InsuranceType { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;
        public int? State { get; set; }
        public int? Country { get; set; }

        [Required]
        public string Fax { get; set; } = string.Empty;

        [Required]
        public string Zip { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string CarrierPayerID { get; set; } = string.Empty;

        [Required]
        public bool DayClubByProvider { get; set; }

        [Required]
        public string TPLCode { get; set; } = string.Empty;
        public string InsOthers { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public bool IsEDIPayer { get; set; }

        [Required]
        public bool IsPractitionerIsRenderingProvider { get; set; }
        public int? Form1500PrintFormat { get; set; }

        [Required]
        public string AdditionalClaimInfo { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string ApartmentNumber { get; set; }

        [Required]
        public bool AcceptAssignment { get; set; }

        [Required]
        public bool DisplayInPatientPortal { get; set; }

        [Required]
        public string TaxId { get; set; } = string.Empty;
    }
}
