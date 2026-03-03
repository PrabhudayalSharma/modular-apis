using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("AttendeeDetails", Schema = "cms")]
    public class AttendeeDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttendeeId { get; set; }
        public string AttendeeName { get; set; }

        [MaxLength(450)]
        [Required]
        public string MeetingName { get; set; } = string.Empty;

        [Required]
        public int Role { get; set; }
        public string AttendeeUID { get; set; }
    }
}
