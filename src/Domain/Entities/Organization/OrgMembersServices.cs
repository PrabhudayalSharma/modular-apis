using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMembersServices", Schema = "org")]
    public class OrgMembersServices : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMembersServicesId { get; set; }

        [Required]
        public int OrgMemberUserId { get; set; }

        [Required]
        public int ServiceId { get; set; }
    }
}
