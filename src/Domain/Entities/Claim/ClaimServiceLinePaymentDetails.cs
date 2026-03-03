using Domain.Common;
using Domain.Entities.Master;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimServiceLinePaymentDetails", Schema = "clm")]
    public class ClaimServiceLinePaymentDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimServiceLinePaymentDetailsId { get; set; }

        [ForeignKey("ClaimServiceLine_ServiceLineId")]
        public int? ServiceLineId { get; set; }
        public decimal? Amount { get; set; }

        [MaxLength(100)]
        public string DescriptionType { get; set; }

        [ForeignKey("MasterPaymentTypes_PaymentTypeId")]
        public int? PaymentTypeId { get; set; }

        [MaxLength(50)]
        public string AdjustmentGroupCode { get; set; }

        [MaxLength(50)]
        public string AdjustmentReasonCode { get; set; }

        [ForeignKey("ClientInsuranceAndSubscriberInfo_PatientInsuranceId")]
        public int? PatientInsuranceId { get; set; }

        [ForeignKey("ClientInfo_PatientId")]
        public int? PatientId { get; set; }
        public DateTime? PaymentDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        [MaxLength(10)]
        public string CreditDebitFlagCode { get; set; }

        [MaxLength(10)]
        public string PaymentMethodCode { get; set; }

        [MaxLength(50)]
        public string EDIReferenceNumber { get; set; }
        public DateTime? ResponseProductionDate { get; set; }

        [MaxLength(10)]
        public string SenderDFIType { get; set; }

        [MaxLength(50)]
        public string SenderDFINumber { get; set; }

        [MaxLength(10)]
        public string SenderAccountNumberQualifier { get; set; }

        [MaxLength(50)]
        public string SenderAccountNumber { get; set; }

        [MaxLength(10)]
        public string ReceiverDFIType { get; set; }

        [MaxLength(50)]
        public string ReceiverDFINumber { get; set; }

        [MaxLength(10)]
        public string ReceiverAccountNumberQualifier { get; set; }

        [MaxLength(50)]
        public string ReceiverAccountNumber { get; set; }

        [MaxLength(10)]
        public string ClaimStatusCode { get; set; }

        [Required]
        public int ERAClaimId { get; set; }

        [MaxLength(500)]
        public string PaymentCheckDetail { get; set; }
        public int? ERAAdjustmentId { get; set; }
        public int? InsuranceTypeId { get; set; }

        public ClientInfo ClientInfo_PatientId { get; set; }
        public ClientInsuranceAndSubscriberInfo ClientInsuranceAndSubscriberInfo_PatientInsuranceId { get; set; }
        public MasterPaymentTypes MasterPaymentTypes_PaymentTypeId { get; set; }
        public ClaimServiceLine ClaimServiceLine_ServiceLineId { get; set; }
    }
}
