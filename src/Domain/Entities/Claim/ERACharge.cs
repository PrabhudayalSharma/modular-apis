using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ERACharge", Schema = "clm")]
    public class ERACharge : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ERAChargeId { get; set; }
        public string ChgId { get; set; }

        [Required]
        public DateTime FromDos { get; set; }
        public string Mod4 { get; set; }
        public decimal? Paid { get; set; }
        public decimal? Allowed { get; set; }
        public string ProcCode { get; set; }
        public decimal? ChargeAmt { get; set; }
        public string ThruDos { get; set; }
        public string Mod1 { get; set; }
        public string Mod3 { get; set; }
        public string Mod2 { get; set; }
        public int? Units { get; set; }

        [ForeignKey("ERAClaim_ERAClaimId")]
        public int? ERAClaimId { get; set; }

        public ERAClaim ERAClaim_ERAClaimId { get; set; }
    }
}
