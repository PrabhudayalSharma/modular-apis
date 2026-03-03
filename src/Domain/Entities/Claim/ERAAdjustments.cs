using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ERAAdjustments", Schema = "clm")]
    public class ERAAdjustments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ERAAdjustmentId { get; set; }
        public decimal? Amount { get; set; }
        public string Group { get; set; }
        public string Code { get; set; }

        [ForeignKey("ERACharge_ChargeId")]
        public int? ChargeId { get; set; }

        public ERACharge ERACharge_ChargeId { get; set; }
    }
}
