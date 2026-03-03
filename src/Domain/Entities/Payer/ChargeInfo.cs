using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Payer
{
    [Table("ChargeInfo", Schema = "pay")]
    public class ChargeInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChargeInfoId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }
        public string Amount { get; set; }
        public int? ProviderId { get; set; }
        public int? AppoinmentId { get; set; }
        public string ChargeId { get; set; }

        [Required]
        public bool IsRefunded { get; set; }
        public string RefundAmount { get; set; }
        public string RefundReason { get; set; }
        public DateTime? RefundDate { get; set; }
        public int? RefundType { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
