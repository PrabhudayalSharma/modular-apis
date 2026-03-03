using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("Organizations", Schema = "dbo")]
    public class Organizations : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrganizationId { get; set; }

        [MaxLength(500)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public bool isLoginFirstTime { get; set; }

        [MaxLength(500)]
        [Required]
        public string Token { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string ResetToken { get; set; } = string.Empty;
        public Guid? Guid { get; set; }

        [MaxLength(3)]
        public string UserTimeZone { get; set; }
    }
}
