using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientCreditCardInfo", Schema = "pat")]
    public class ClientCreditCardInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientCreditCardInfoId { get; set; }
        public int? ClientId { get; set; }
        public int? TypeOfCardId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string CardNumber { get; set; } = string.Empty;
        public DateTime? ExpDate { get; set; }

        [Required]
        public string CVV { get; set; } = string.Empty;
        public bool? ConsentToChargeBalanceOnFile { get; set; }
    }
}
