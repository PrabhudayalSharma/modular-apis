using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Payer
{
    [Table("CustomerInfo", Schema = "pay")]
    public class CustomerInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CardInfoId { get; set; }

        [Required]
        public string CustomerId { get; set; } = string.Empty;

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
