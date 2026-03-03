using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency
{
    public class ClinicalStaffDetailsDto
    {
        public int AgencyMemberId { get; set; }
        public int OrganizationId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; } = string.Empty;
        public string AgencyEmail { get; set; } = string.Empty;
        public string PersonalEmail { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? NPINumber { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? PhoneNo { get; set; } = string.Empty;
        public MemberAuthDetails? MemberAuthDetails { get; set; }
        public List<OrgMemberSpeciality>? OrgMemberSpeciality { get; set; }
        public List<OrgMemberServices>? OrgMemberServices { get; set; }
        public string? InsurancesAccepted { get; set; }

        public string? UserName { get; set; }
    }
}
