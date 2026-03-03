using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("CalendarTrackRecords", Schema = "org")]
    public class CalendarTrackRecords : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CalendarTrackRecordsId { get; set; }

        [Required]
        public int UserTypeId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public int AppointmentTypeId { get; set; }

        [MaxLength(100)]
        public string CurrentWorkingDate { get; set; }

        [MaxLength(10)]
        public string CalendarViewType { get; set; }
        public int? SlotViewId { get; set; }
    }
}
