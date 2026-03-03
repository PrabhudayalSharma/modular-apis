using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("AuditLogTable", Schema = "dbo")]
    public class AuditLogTable : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditLogTableId { get; set; }

        [MaxLength(100)]
        public string TableName { get; set; }
        public int? OrganizationID { get; set; }
    }
}
