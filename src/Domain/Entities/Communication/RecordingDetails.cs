using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("RecordingDetails", Schema = "cms")]
    public class RecordingDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecordingId { get; set; }

        [ForeignKey("MeetingDetails_MeetingId")]
        [Required]
        public int MeetingId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [Required]
        public bool IsRecordingStarted { get; set; }
        public string RecordingInfo { get; set; }

        [Required]
        public string taskId { get; set; } = string.Empty;

        public MeetingDetails MeetingDetails_MeetingId { get; set; }
    }
}
