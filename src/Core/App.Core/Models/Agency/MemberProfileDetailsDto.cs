using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency
{
    public class MemberProfileDetailsDto
    {
        public int OrgMemberUserId { get; set; }
        public int OrganizationId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? GenderId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? PhoneNo { get; set; } = string.Empty;
        public string? NPI { get; set; } = string.Empty;
        public List<OrgMemberSpeciality>? OrgMembersSpeciality { get; set; }
        public List<OrgMemberServices>? OrgMembersServices { get; set; }
        public MemberAuthDetails? MemberAuthDetails { get; set; }
    }


}
