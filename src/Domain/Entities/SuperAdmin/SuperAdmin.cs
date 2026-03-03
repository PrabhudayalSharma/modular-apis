using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("SuperAdmin", Schema = "dbo")]
    public class SuperAdmin : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SuperAdminLoginId { get; set; }

        [MaxLength(500)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string MiddleName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Password { get; set; } = string.Empty;
        public int? RoleId { get; set; }

        [MaxLength(20)]
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public bool IsBlock { get; set; }
        public DateTime? BlockDateTime { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;
        public Guid? Guid { get; set; }

        [MaxLength(50)]
        public string ForgotToken { get; set; }

        [MaxLength(50)]
        public string OtpToken { get; set; }
        public DateTime? OtpExpiry { get; set; }
        public bool? IsLoggedin { get; set; }
        public DateTime? LastLoggedinTime { get; set; }
        public DateTime? LastLoggedoutTime { get; set; }
        public bool? IsDatabaseAccess { get; set; }
        public bool? IsConfigurationsAccess { get; set; }
        public bool? IsUsersAccess { get; set; }
        public bool? IsOrganizationAccess { get; set; }
        public bool? IsOrganizationRequestAccess { get; set; }
        public bool? IsSupportAccess { get; set; }
        public bool? IsAuditLogsAccess { get; set; }
        public bool? IsLoginLogsAccess { get; set; }
        public bool? IsFaqListAccess { get; set; }
    }
}
