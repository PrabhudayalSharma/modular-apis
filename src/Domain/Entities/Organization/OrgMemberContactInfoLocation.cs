using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberContactInfoLocation", Schema = "org")]
    public class OrgMemberContactInfoLocation : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationId { get; set; }

        [ForeignKey("OrgMemberInfo_OrgMemberId")]
        [Required]
        public int OrgMemberId { get; set; }

        [Required]
        public int Location { get; set; }

        public OrgMemberInfo OrgMemberInfo_OrgMemberId { get; set; }
    }
}
