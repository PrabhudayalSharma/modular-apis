using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("PaymentDetails", Schema = "clm")]
    public class PaymentDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentDetailsId { get; set; }

        [Required]
        public DateTime PaidDate { get; set; }
        public string PayerState { get; set; }
        public string PayerCompanyId { get; set; }
        public string PayerAddr1 { get; set; }
        public string ProvRouting { get; set; }
        public string PayerRouting { get; set; }
        public string PayerCity { get; set; }
        public string EraId { get; set; }
        public string PaymentFormat { get; set; }
        public string PayerName { get; set; }
        public decimal? PaidAmount { get; set; }
        public string ProvAccount { get; set; }
        public string PayerAccount { get; set; }
        public string PaymentMethod { get; set; }
        public string PayerZip { get; set; }
        public string CheckNumber { get; set; }
    }
}
