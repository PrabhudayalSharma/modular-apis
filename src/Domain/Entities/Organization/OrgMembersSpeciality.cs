using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMembersSpeciality", Schema = "org")]
    public class OrgMembersSpeciality : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMembersSpecialityId { get; set; }

        [Required]
        public int OrgMemberUserId { get; set; }

        [Required]
        public int SpecialityID { get; set; }
    }
}
