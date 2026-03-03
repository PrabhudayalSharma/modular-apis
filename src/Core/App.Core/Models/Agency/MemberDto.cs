using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace App.Core.Models.Agency
{
    public class MemberDto
    {
        [Required]
        public int OrgMemberId { get; set; }
        [Required]
        public int OrganizationId { get; set; }
        public string ImageData { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public int? SuffixId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? DateOfBirth { get; set; } = string.Empty;
        public string TaxIdOrSSN { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool? HasPortalAccess { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public bool? SignatureOnFile { get; set; } = false;
        public string? SignatureData { get; set; } = string.Empty;
        public string? SignatureimageUrl { get; set; } = string.Empty;
        //true for clinical staff and false for non clinical staff
        public bool IsClinicalMember { get; set; }
        public string? InsuranceCompany { get; set; } = "";
        public string? UserTimeZone { get; set; } = "PST";
        public int? AssignedRoleId { get; set; }
        public IList<OrgMemberEduAndCred>? OrgMemberEduAndCreds { get; set; }
        public IList<OrgMemberContact>? OrgMemberContacts { get; set; }
        //public IList<OrgMemberContactLocation>?  OrgMemberContactLocations { get; set; }
        public List<int>? LocationId { get; set; }
        public List<int>? ServiceId { get; set; }
        public List<int>? SpecialityID { get; set; }

    }
    public class MemberProfileDto
    {
        public int OrgMemberId { get; set; }
        public int OrganizationId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public string ImageData { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public int? SuffixId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string TaxIdOrSSN { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool? HasPortalAccess { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public bool? SignatureOnFile { get; set; } = false;
        public string? InsuranceCompany { get; set; }
        public string? SingnatureData { get; set; } = string.Empty;
        public string? SignatureUrl { get; set; } = string.Empty;
        //true for clinical staff and false for non clinical staff
        public bool IsClinicalMember { get; set; }

        public int UserId { get; set; }

        public string? UserTimeZone { get; set; } = "PST";

        public int? AssignedRoleId { get; set; }
    }
    public class OrgMemberEduAndCred
    {
        public int OrgMemberEducationAndCredId { get; set; }
        //foreign Key
        public int OrgMemberId { get; set; }
        public string Degree { get; set; } = string.Empty;
        public string Credentials { get; set; } = string.Empty;
        public string CAQHid { get; set; } = string.Empty;
        public string NPI { get; set; } = string.Empty;
        public string StateLicense { get; set; } = string.Empty;
        public int? StateLicenseStateId { get; set; }
        public DateTime? SLExpirationDate { get; set; }
        public string? StateLicense2 { get; set; } = string.Empty;
        public int? StateLicenseStateId2 { get; set; }
        public DateTime? SLExpirationDate2 { get; set; }
        public string DEA { get; set; } = string.Empty;
        public DateTime? DEAExpirationDate { get; set; }
        public string CDS { get; set; } = string.Empty;
        public DateTime? CDSEXpirationDate { get; set; }
        public string BoardAffiliationName { get; set; } = string.Empty;
        public string BoardID { get; set; } = string.Empty;
        public DateTime? BoardExpirationDate { get; set; }
        public string? BoardAffiliationName2 { get; set; } = string.Empty;
        public string? BoardID2 { get; set; } = string.Empty;
        public DateTime? BoardExpirationDate2 { get; set; }

    }

    public class OrgMemberContact
    {
        public int OrgMemberContactInfoID { get; set; }
        //foreign key
        public int OrgMemberId { get; set; }
        public string StreetAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int? StateId { get; set; }
        public string? ZipCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string OrgEmail { get; set; } = string.Empty;
        public string PersonalEmail { get; set; } = string.Empty;
        public DateTime? DateOfHire { get; set; }
        public int? Role { get; set; }
        public int? IncidentToSupervisor { get; set; }
    }
    public class OrgMemberContactLocation
    {
        public int LocationId { get; set; }
        //foreign key
        public int OrgMemberId { get; set; }
        public int Location { get; set; }
    }

    public class OrgMemberSpeciality
    {
        public int SpecialityId { get; set; }
        public string? SpecialityName { get; set; }
    }

    public class OrgMemberServices
    {
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
    }
    public class SetActiveIactiveAgencyDto
    {
        public int OrgMemberId { get; set; }
        public bool IsActive { get; set; }
    }

    public class HasPortalAccessDto
    {
        public int OrgMemberId { get; set; }
        public bool HasPortalAccess { get; set; }
    }

    public class OrgMemberListDto
    {
        public int OrgMemberId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class OrgMemberListRequestDto
    {
        public int? OrganizationId { get; set; }
        public bool IsClinicalMember { get; set; }
    }


    public class MemberListRequestDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }
        public int OrganizationId { get; set; } = 0;
        public bool isClinical { get; set; }
        public int? RoleId { get; set; } = 0;
        public int? IsActive { get; set; } = -1;
        public string? SortOrder { get; set; } = string.Empty;
        public string? SortColumn { get; set; } = string.Empty;
    }

    public class MemberAuthDetails
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    public class ProviderSignature
    {
        public string providerSigneture { get; set; }
    }
    public class HasAgencyAccessDto
    {
        public int OrgMemberId { get; set; }
        public bool HasOrgAccess { get; set; }
    }
    public class MemberRequestDto
    {
        public int OrgMemberId { get; set; }

    }
    public class MemberDetailsDto
    {
        public int OrgMemberId { get; set; }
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
        public int UserId { get; set; }
        public int totalrecords { get; set; }
    }
}
