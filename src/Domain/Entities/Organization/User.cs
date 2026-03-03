using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("User", Schema = "org")]
    public class User : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [MaxLength(100)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(500)]
        [Required]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string MobileNo { get; set; } = string.Empty;
        public int? RoleId { get; set; }

        [MaxLength(3)]
        public string UserTimeZone { get; set; }

        [MaxLength(50)]
        public string ForgotToken { get; set; }

        [MaxLength(10)]
        public string OTPtoken { get; set; }
        public DateTime? OTPexpiry { get; set; }

        [MaxLength(50)]
        public string Guid { get; set; }
        public int? OrganizationId { get; set; }
        public bool? IsLoggedin { get; set; }
        public DateTime? LastLoggedinTime { get; set; }
        public DateTime? LastLoggedoutTime { get; set; }
        public string ProfileImage { get; set; }
    }
}
