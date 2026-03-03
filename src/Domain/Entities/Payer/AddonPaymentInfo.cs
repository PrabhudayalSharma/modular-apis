using Domain.Common;
using Domain.Entities.Claim;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Payer
{
    [Table("AddonPaymentInfo", Schema = "pay")]
    public class AddonPaymentInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AddonPaymentId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }
        public int? AppoinmentId { get; set; }
        public int? AppointmentTypeInfoId { get; set; }
        public string AddonCPTAmount { get; set; }

        [ForeignKey("ClaimServiceLine_ClaimServiceLineId")]
        public int? ClaimServiceLineId { get; set; }

        public ClaimServiceLine ClaimServiceLine_ClaimServiceLineId { get; set; }
        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
