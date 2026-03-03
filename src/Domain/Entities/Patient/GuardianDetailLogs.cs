using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("GuardianDetailLogs", Schema = "pat")]
    public class GuardianDetailLogs : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int GuardianId { get; set; }
        public int? ClientId { get; set; }

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string MiddleInitail { get; set; } = string.Empty;
        public int? Suffix { get; set; }
        public string DOB { get; set; }
        public int? RelationshipId { get; set; }

        [Required]
        public string Phones { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; }
        public string AptOrUnit { get; set; }
        public string City { get; set; }
        public string SecondaryPhone { get; set; }
        public int? StateId { get; set; }
        public string ZipCode { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
