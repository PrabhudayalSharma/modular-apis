using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberUser", Schema = "org")]
    public class OrgMemberUser : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberUserId { get; set; }

        [MaxLength(100)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
