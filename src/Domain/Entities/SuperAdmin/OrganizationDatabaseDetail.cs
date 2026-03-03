using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("OrganizationDatabaseDetail", Schema = "dbo")]
    public class OrganizationDatabaseDetail : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DatabaseDetailId { get; set; }

        [MaxLength(100)]
        [Required]
        public string ServerName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string DatabaseName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string ConnectionString { get; set; } = string.Empty;

        [Required]
        public bool IsCentralised { get; set; }
        public int? VersionId { get; set; }

        [Required]
        public Guid Guid { get; set; }
    }
}
