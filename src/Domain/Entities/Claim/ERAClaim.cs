using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ERAClaim", Schema = "clm")]
    public class ERAClaim : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ERAClaimId { get; set; }

        [Required]
        public DateTime FromDos { get; set; }
        public decimal? TotalPaid { get; set; }
        public string ThruDos { get; set; }
        public string CrossoverCarrier { get; set; }
        public string StatusCode { get; set; }
        public string PayerIcn { get; set; }
        public string CrossoverId { get; set; }
        public int? Pcn { get; set; }
        public decimal? TotalCharge { get; set; }

        [ForeignKey("PaymentDetails_PaymentId")]
        public int? PaymentId { get; set; }

        public PaymentDetails PaymentDetails_PaymentId { get; set; }
    }
}
