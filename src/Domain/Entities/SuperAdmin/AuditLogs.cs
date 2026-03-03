using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("AuditLogs", Schema = "dbo")]
    public class AuditLogs : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditLogsId { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }

        [MaxLength(20)]
        public string Action { get; set; }

        [ForeignKey("AuditLogColumn_AuditLogColumnId")]
        public int? AuditLogColumnId { get; set; }
        public int? ClientId { get; set; }
        public int? userType { get; set; }

        [MaxLength(200)]
        public string ScreenName { get; set; }
        public string EncryptionCode { get; set; }
        public bool? AccessedToDelete { get; set; }

        [MaxLength(200)]
        public string ParentInfo { get; set; }

        [MaxLength(200)]
        public string IPAddress { get; set; }
        public int? OrganizationID { get; set; }

        [MaxLength(100)]
        public string LoginAttempt { get; set; }

        [ForeignKey("Organizations_OrganizationsOrganizationId")]
        public int? OrganizationsOrganizationId { get; set; }
        public int? TablePkId { get; set; }

        public AuditLogColumn AuditLogColumn_AuditLogColumnId { get; set; }
        public Organizations Organizations_OrganizationsOrganizationId { get; set; }
    }
}
