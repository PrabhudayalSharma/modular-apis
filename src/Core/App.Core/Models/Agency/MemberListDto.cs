using System;

namespace App.Core.Models.Agency
{
    public class MemberListDto
    {
        public int AgencyMemberId { get; set; }
        public int OrganizationId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public bool? HasPortalAccess { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public int? Role { get; set; }
        public string? RoleName { get; set; }
        public bool IsClinicalMember { get; set; }
        public bool? HasAgencyAccess { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime? DateOfHire { get; set; }
    }
}
