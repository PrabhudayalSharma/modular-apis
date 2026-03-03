using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization.GroupAssignment
{
    [Table("OrgGroupAssignment", Schema = "org")]
    public class OrgGroupAssignment : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GroupAssignmentId { get; set; }
        public string? GroupId { get; set; }
        public string? GroupName { get; set; }
        public int? PrimaryProviderId { get; set; }
        public int? SeconderyProviderId { get; set; }
        public string? CPTCode { get; set; }
        public int? MIN { get; set; }
        public int? MAX { get; set; }
        public int? ApptDuration { get; set; }
        public int? LocationId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public int? OrganizationId { get; set; }
    }
}
