using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("MasterTimeZone", Schema = "dbo")]
    public class MasterTimeZone : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TimeZoneId { get; set; }

        [MaxLength(500)]
        [Required]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string ShortName { get; set; } = string.Empty;

        [Required]
        public decimal StandardTimeOffset { get; set; }

        [Required]
        public decimal DayLightSavingTimeOffset { get; set; }
    }
}
