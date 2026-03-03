using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientMailingAddressLog", Schema = "pat")]
    public class ClientMailingAddressLog : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int ClientMailingAddressId { get; set; }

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
    }
}
