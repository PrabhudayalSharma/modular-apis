using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientContactInfoLog", Schema = "pat")]
    public class ClientContactInfoLog : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int ClientContactInfoId { get; set; }

        [Required]
        public int ClientId { get; set; }
        public int? ContactTypeId { get; set; }

        [Required]
        public string Phone { get; set; } = string.Empty;
        public int? PreferenceId { get; set; }

        [Required]
        public string PrimaryEmail { get; set; } = string.Empty;

        [Required]
        public string SecondaryEmail { get; set; } = string.Empty;
        public string AppointmentRemindersId { get; set; }

        [Required]
        public string SecondaryPhone { get; set; } = string.Empty;
        public int? SecondaryContactTypeId { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
