using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientCardInfo", Schema = "pat")]
    public class ClientCardInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CardId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [MaxLength(50)]
        [Required]
        public string CardName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string CardNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string ExpDate { get; set; } = string.Empty;

        [Required]
        public bool ChargeBal { get; set; }

        [MaxLength(50)]
        [Required]
        public string CardCVV { get; set; } = string.Empty;
    }
}
