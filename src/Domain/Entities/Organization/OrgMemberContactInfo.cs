using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberContactInfo", Schema = "org")]
    public class OrgMemberContactInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberContactInfoID { get; set; }

        [ForeignKey("OrgMemberInfo_OrgMemberId")]
        [Required]
        public int OrgMemberId { get; set; }

        [MaxLength(200)]
        [Required]
        public string StreetAddress { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string City { get; set; } = string.Empty;
        public int? StateId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ZipCode { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string PersonalEmail { get; set; } = string.Empty;
        public DateTime? DateOfHire { get; set; }
        public int? Role { get; set; }
        public int? IncidentToSupervisor { get; set; }

        [MaxLength(50)]
        [Required]
        public string OrgEmail { get; set; } = string.Empty;

        public OrgMemberInfo OrgMemberInfo_OrgMemberId { get; set; }
    }
}
