using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterRecurringSchedule", Schema = "mst")]
    public class MasterRecurringSchedule : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecurringScheduleId { get; set; }

        [MaxLength(50)]
        public string RecurringScheduleName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
