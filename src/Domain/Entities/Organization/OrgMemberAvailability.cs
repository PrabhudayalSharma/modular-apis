using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberAvailability", Schema = "org")]
    public class OrgMemberAvailability : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberAvailabilityId { get; set; }

        [Required]
        public int OrgMemberUserId { get; set; }
        public int? DayId { get; set; }
        public DateTime? Date { get; set; }

        [MaxLength(50)]
        [Required]
        public string StartTime { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string EndTime { get; set; } = string.Empty;

        [Required]
        public bool isAvailable { get; set; }
        public int? LocationId { get; set; }
        public int? ReasonId { get; set; }

        [Required]
        public string Duration { get; set; } = string.Empty;
    }
}
