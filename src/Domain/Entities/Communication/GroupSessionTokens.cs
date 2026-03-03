using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("GroupSessionTokens", Schema = "cms")]
    public class GroupSessionTokens : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionTokenId { get; set; }

        [ForeignKey("GroupSessions_SessionId")]
        [Required]
        public int SessionId { get; set; }

        [ForeignKey("GroupSessionInvitations_SessionInvitationId")]
        public int? SessionInvitationId { get; set; }

        [Required]
        public string TokenKey { get; set; } = string.Empty;

        [Required]
        public double TokenExpiry { get; set; }
        public int? OrganizationId { get; set; }

        public GroupSessions GroupSessions_SessionId { get; set; }
        public GroupSessionInvitations GroupSessionInvitations_SessionInvitationId { get; set; }
    }
}
