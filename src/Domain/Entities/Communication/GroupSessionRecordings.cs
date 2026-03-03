using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("GroupSessionRecordings", Schema = "cms")]
    public class GroupSessionRecordings : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionRecordingId { get; set; }

        [ForeignKey("GroupSessions_SessionId")]
        [Required]
        public int SessionId { get; set; }

        [Required]
        public string ArchiveId { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }

        public GroupSessions GroupSessions_SessionId { get; set; }
    }
}
