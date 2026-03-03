using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClaimUploadResponse", Schema = "clm")]
    public class ClaimUploadResponse : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClaimUploadResponseId { get; set; }

        [ForeignKey("ClientInfo_PatientId")]
        [Required]
        public int PatientId { get; set; }

        [ForeignKey("ClientAppointments_EncounterId")]
        public int? EncounterId { get; set; }

        [Required]
        public string ClaimId { get; set; } = string.Empty;

        [Required]
        public string ClaimMDId { get; set; } = string.Empty;

        [Required]
        public string BatchId { get; set; } = string.Empty;

        [Required]
        public string BillNpi { get; set; } = string.Empty;

        [Required]
        public string BillTaxId { get; set; } = string.Empty;

        [Required]
        public string Fdos { get; set; } = string.Empty;

        [Required]
        public string Fileid { get; set; } = string.Empty;

        [Required]
        public string Filename { get; set; } = string.Empty;

        [Required]
        public string InsNumber { get; set; } = string.Empty;

        [Required]
        public string PayerId { get; set; } = string.Empty;

        [Required]
        public string Pcn { get; set; } = string.Empty;

        [Required]
        public string SenderIcn { get; set; } = string.Empty;

        [Required]
        public string SenderName { get; set; } = string.Empty;
        public string SenderId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        public double TotalCharge { get; set; }

        public ClientAppointments ClientAppointments_EncounterId { get; set; }
        public ClientInfo ClientInfo_PatientId { get; set; }
    }
}
