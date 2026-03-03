using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Payer
{
    [Table("CardInfo", Schema = "pay")]
    public class CardInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CardInfoId { get; set; }

        [Required]
        public string CustomerId { get; set; } = string.Empty;

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string CardId { get; set; } = string.Empty;

        [Required]
        public string TokenId { get; set; } = string.Empty;

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
