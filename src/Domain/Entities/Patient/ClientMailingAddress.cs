using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientMailingAddress", Schema = "pat")]
    public class ClientMailingAddress : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientMailingAddressId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [MaxLength(500)]
        public string MailingAddress { get; set; }

        [MaxLength(500)]
        public string MailingAptOrUnit { get; set; }

        [MaxLength(500)]
        public string MailingCityName { get; set; }
        public int? MailingStateId { get; set; }

        [MaxLength(500)]
        public string MailingZipCode { get; set; }
        public bool? SameAsPrimaryAddress { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
