using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterAppointmentType", Schema = "mst")]
    public class MasterAppointmentType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentTypeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string AppointmentTypeName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
