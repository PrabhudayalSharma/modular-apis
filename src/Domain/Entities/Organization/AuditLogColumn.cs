using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("AuditLogColumn", Schema = "org")]
    public class AuditLogColumn : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditLogColumnId { get; set; }

        [MaxLength(100)]
        public string ColumnName { get; set; }

        [ForeignKey("AuditLogTable_AuditLogTableId")]
        [Required]
        public int AuditLogTableId { get; set; }

        [MaxLength(2000)]
        public string Query { get; set; }

        public AuditLogTable AuditLogTable_AuditLogTableId { get; set; }
    }
}
