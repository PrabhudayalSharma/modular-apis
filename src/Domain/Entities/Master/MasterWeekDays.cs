using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterWeekDays", Schema = "mst")]
    public class MasterWeekDays : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterWeekDaysId { get; set; }

        [MaxLength(50)]
        [Required]
        public string WeekDayName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
