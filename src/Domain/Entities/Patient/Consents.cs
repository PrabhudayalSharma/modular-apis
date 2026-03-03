using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("Consents", Schema = "pat")]
    public class Consents : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConsentsId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? GuardianId { get; set; }

        [MaxLength(50)]
        public string GuardianName { get; set; }
        public string Signature { get; set; }

        [Required]
        public int FormTypeId { get; set; }

        [Required]
        public DateTime SignOn { get; set; }

        [Required]
        public int Status { get; set; }
        public int? EmergencyContactId { get; set; }

        [MaxLength(255)]
        public string EmergencyContactAddress { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
