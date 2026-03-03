using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("CalenderSelectedProviders", Schema = "org")]
    public class CalenderSelectedProviders : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CalenderSelectedProvidersId { get; set; }

        [ForeignKey("CalendarTrackRecords_CalendarTrackRecordsId")]
        [Required]
        public int CalendarTrackRecordsId { get; set; }

        [Required]
        public int ProviderId { get; set; }

        public CalendarTrackRecords CalendarTrackRecords_CalendarTrackRecordsId { get; set; }
    }
}
