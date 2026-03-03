using Domain.Common;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("Claims", Schema = "clm")]
    public class Claims : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimId { get; set; }

        [Required]
        public DateTime DOS { get; set; }
        public int? ServiceLocationID { get; set; }

        [ForeignKey("MasterClaimStatus_ClaimStatus")]
        public int? ClaimStatus { get; set; }

        [ForeignKey("OrgMemberInfo_ProviderId")]
        public int? ProviderId { get; set; }

        [ForeignKey("OrgMemberInfo_RenderingProviderId")]
        public int? RenderingProviderId { get; set; }

        [ForeignKey("ClientInsuranceAndSubscriberInfo_PatientInsuranceId")]
        public int? PatientInsuranceId { get; set; }

        [Required]
        public int PatientId { get; set; }
        public int? OfficeAddressID { get; set; }
        public int? OrganizationId { get; set; }

        [MaxLength(1000)]
        public string CustomAddress { get; set; }

        [ForeignKey("ClientAddressContactInfo_PatientAddressID")]
        [Required]
        public int PatientAddressID { get; set; }

        [MaxLength(200)]
        public string AdditionalClaimInfo { get; set; }
        public int? SubmissionType { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? ClaimPaymentStatus { get; set; }
        public DateTime? ClaimSettledDate { get; set; }

        [ForeignKey("ClientInfo_ClientInfoId")]
        public int? ClientInfoId { get; set; }
        public int? AppointmentId { get; set; }
        public string Filename { get; set; }
        public string PatNameForIns { get; set; }
        public bool? IsPatientResponsible { get; set; }

        public MasterClaimStatus MasterClaimStatus_ClaimStatus { get; set; }
        public ClientInfo ClientInfo_ClientInfoId { get; set; }
        public ClientAddressContactInfo ClientAddressContactInfo_PatientAddressID { get; set; }
        public ClientInsuranceAndSubscriberInfo ClientInsuranceAndSubscriberInfo_PatientInsuranceId { get; set; }
        public OrgMemberInfo OrgMemberInfo_ProviderId { get; set; }
        public OrgMemberInfo OrgMemberInfo_RenderingProviderId { get; set; }
    }
}
