using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientInfoLog", Schema = "pat")]
    public class ClientInfoLog : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public string ImageUrl { get; set; }
        public string MRN { get; set; }
        public string PreferredName { get; set; }
        public string DOB { get; set; }

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(100)]
        public string FirstName { get; set; }
        public string MiddleInitail { get; set; }
        public int? Suffix { get; set; }
        public int? GenderAssignedId { get; set; }
        public string SSN { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? RaceId { get; set; }
        public int? EthinicityId { get; set; }

        [Required]
        public bool IsSignatureOnFile { get; set; }

        [Required]
        public bool IsNoticesOnFile { get; set; }

        [Required]
        public bool HasPortalAccess { get; set; }

        [MaxLength(255)]
        public string FormerNames { get; set; }
        public int? PronounsId { get; set; }
        public string EmailId { get; set; }

        [MaxLength(255)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public bool IsLock { get; set; }
        public string FinancialSignatureData { get; set; }
        public int? GenderExpressionId { get; set; }

        [Required]
        public bool SelfPay { get; set; }
        public string Notes { get; set; }

        [MaxLength(100)]
        public string Username { get; set; }
        public int? VersionId { get; set; }
        public int? UserId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
