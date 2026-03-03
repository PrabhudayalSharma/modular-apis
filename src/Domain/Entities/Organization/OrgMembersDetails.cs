using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMembersDetails", Schema = "org")]
    public class OrgMembersDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMembersDetailsId { get; set; }

        [ForeignKey("OrgMemberUser_OrgMemberUserId")]
        [Required]
        public int OrgMemberUserId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string MiddleName { get; set; }

        [MaxLength(50)]
        [Required]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Address { get; set; }
        public int? CountryId { get; set; }

        [MaxLength(30)]
        public string Unit { get; set; }

        [MaxLength(50)]
        public string CityName { get; set; }
        public int? StateId { get; set; }

        [MaxLength(20)]
        public string ZipCode { get; set; }
        public int? DegreeId { get; set; }

        [MaxLength(50)]
        public string PractitionerLicenseNumber { get; set; }

        [MaxLength(50)]
        public string NPI { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfHire { get; set; }
        public int? RoleId { get; set; }

        [MaxLength(50)]
        [Required]
        public string Email { get; set; } = string.Empty;
        public int? GenderId { get; set; }

        [MaxLength(50)]
        public string CHAQID { get; set; }

        [MaxLength(20)]
        public string PhoneNo { get; set; }

        [MaxLength(50)]
        public string TaxId { get; set; }
        public int? PayrollGroupId { get; set; }
        public double? AssessmentFromRate { get; set; }
        public double? TreatmentNotesRate { get; set; }
        public int? LocationId { get; set; }

        [MaxLength(200)]
        public string ImageUrl { get; set; }

        [Required]
        public bool IsPortalAccess { get; set; }
        public int? LaunguageId { get; set; }

        public OrgMemberUser OrgMemberUser_OrgMemberUserId { get; set; }
    }
}
