using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("UserPasswordHistory", Schema = "org")]
    public class UserPasswordHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? UserId { get; set; }

        [Required]
        public int UserTypeId { get; set; }

        [MaxLength(500)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public DateTime LogDate { get; set; }
    }
}
