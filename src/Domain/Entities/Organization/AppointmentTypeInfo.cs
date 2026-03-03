using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("AppointmentTypeInfo", Schema = "org")]
    public class AppointmentTypeInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentTypeInfoId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int? AppointmentId { get; set; }
        public decimal? Fees { get; set; }

        [MaxLength(50)]
        public string ModifierId { get; set; }
    }
}
