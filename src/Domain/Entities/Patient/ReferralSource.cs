using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ReferralSource", Schema = "pat")]
    public class ReferralSource : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReferralId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? ReferralSourceId { get; set; }
        public string ReferralFullName { get; set; }
        public string Address { get; set; }
        public string Organization { get; set; }

        [MaxLength(300)]
        public string ReferralPhone { get; set; }

        [MaxLength(300)]
        public string ReferralEmail { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
