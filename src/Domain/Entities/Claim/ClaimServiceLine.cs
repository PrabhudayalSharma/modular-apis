using Domain.Common;
using Domain.Entities.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimServiceLine", Schema = "clm")]
    public class ClaimServiceLine : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimServiceLineId { get; set; }

        [ForeignKey("Claims_ClaimId")]
        [Required]
        public int ClaimId { get; set; }

        [MaxLength(200)]
        [Required]
        public string ServiceCode { get; set; } = string.Empty;

        [MaxLength(5)]
        public string Modifier1 { get; set; }
        public decimal? RateModifier1 { get; set; }

        [MaxLength(5)]
        public string Modifier2 { get; set; }
        public decimal? RateModifier2 { get; set; }

        [MaxLength(5)]
        public string Modifier3 { get; set; }
        public decimal? RateModifier3 { get; set; }

        [MaxLength(5)]
        public string Modifier4 { get; set; }
        public decimal? RateModifier4 { get; set; }

        [Required]
        public decimal Rate { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }
        public string DiagnosisCodePointer1 { get; set; }
        public string DiagnosisCodePointer2 { get; set; }
        public string DiagnosisCodePointer3 { get; set; }
        public string DiagnosisCodePointer4 { get; set; }
        public string AuthorizationNumber { get; set; }
        public bool? IsBillable { get; set; }
        public bool? IsPatientResponsible { get; set; }

        [ForeignKey("OrgMemberInfo_ClinicianId")]
        public int? ClinicianId { get; set; }

        [ForeignKey("OrgMemberInfo_RenderingProviderId")]
        public int? RenderingProviderId { get; set; }

        [MaxLength(1000)]
        public string CustomAddress { get; set; }
        public int? CustomAddressID { get; set; }
        public int? OfficeAddressID { get; set; }
        public int? AppointmentTypeId { get; set; }
        public bool? IsPrimary { get; set; }
        public string PlaceOfService { get; set; }

        public Claims Claims_ClaimId { get; set; }
        public OrgMemberInfo OrgMemberInfo_ClinicianId { get; set; }
        public OrgMemberInfo OrgMemberInfo_RenderingProviderId { get; set; }
    }
}
