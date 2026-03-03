using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberInfo", Schema = "org")]
    public class OrgMemberInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string MiddleName { get; set; } = string.Empty;
        public int? SuffixId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DisplayName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        [Required]
        public string TaxIdOrSSN { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public bool IsClinicalMember { get; set; }
        public bool? HasPortalAccess { get; set; }

        [MaxLength(200)]
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Notes { get; set; }
        public bool? SignatureOnFile { get; set; }

        [MaxLength(1000)]
        public string InsuranceCompany { get; set; }

        [MaxLength(300)]
        public string SignatureUrl { get; set; }
        public bool? HasOrgAccess { get; set; }
        public int? UserId { get; set; }
        public int? AssignedRoleId { get; set; }
    }
}
