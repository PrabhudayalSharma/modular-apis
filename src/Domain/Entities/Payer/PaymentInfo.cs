using Domain.Common;
using Domain.Entities.Claim;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Payer
{
    [Table("PaymentInfo", Schema = "pay")]
    public class PaymentInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }
        public string Amount { get; set; }
        public int? AppoinmentId { get; set; }
        public int? PayemntType { get; set; }
        public string PrimaryCPTAmount { get; set; }

        [ForeignKey("ClaimServiceLine_ClaimServiceLineId")]
        public int? ClaimServiceLineId { get; set; }

        public ClaimServiceLine ClaimServiceLine_ClaimServiceLineId { get; set; }
        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
