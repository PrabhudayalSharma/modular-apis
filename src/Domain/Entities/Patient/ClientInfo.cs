using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientInfo", Schema = "pat")]
    public class ClientInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        //[Required]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public string MRN { get; set; } = string.Empty;

        //[Required]
        public string PreferredName { get; set; } = string.Empty;

        [Required]
        public string DOB { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        //[Required]
        public string FirstName { get; set; } = string.Empty;

        //[Required]
        public string MiddleInitail { get; set; } = string.Empty;
        public int? Suffix { get; set; }
        public int? GenderAssignedId { get; set; }
        public string SSN { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? RaceId { get; set; }
        public int? EthinicityId { get; set; }

        //[Required]
        public bool IsSignatureOnFile { get; set; }

        //[Required]
        public bool IsNoticesOnFile { get; set; }

        //[Required]
        public bool HasPortalAccess { get; set; }

        //[Required]
        public string FormerNames { get; set; } = string.Empty;
        public int? PronounsId { get; set; }

        //[Required]
        public string EmailId { get; set; } = string.Empty;

        //[Required]
        public string Password { get; set; } = string.Empty;

        //[Required]
        public bool IsLock { get; set; }

        //[Required]
        public string FinancialSignatureData { get; set; } = string.Empty;
        public int? GenderExpressionId { get; set; }

        //[Required]
        public bool SelfPay { get; set; }
        public string Notes { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
        public int? VersionId { get; set; }
        public int? UserId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
