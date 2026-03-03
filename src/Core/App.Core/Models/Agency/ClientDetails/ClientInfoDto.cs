using System.Collections.Generic;

namespace App.Core.Models.Agency.ClientDetails
{
    public class ClientInfoDto
    {
        public int OrganizationId { get; set; }
        public int? ClientId { get; set; }
        public string? ImageData { get; set; }
        public string? MRN { get; set; }
        public string? PreferredName { get; set; }
        public string? FormerNames { get; set; }
        public int? PronounsId { get; set; }
        public string? DOB { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleInitial { get; set; }
        public int? Suffix { get; set; }
        public int? GenderAssignedId { get; set; }
        public int? GenderExpressionId { get; set; }
        public string? SSN { get; set; }
        public int MaritalStatusId { get; set; }
        public int? RaceId { get; set; }
        public int? EthinicityId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsLock { get; set; }
        public bool SelfPay { get; set; }
        public bool IsSignatureOnFile { get; set; }
        public bool IsNoticesOnFile { get; set; }
        public bool HasPortalAccess { get; set; }
        public string? EmailId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public string? FinancialSignatureData { get; set; } = string.Empty;
        public string? TimeZoneName { get; set; } = string.Empty;
        public string? ScreenName { get; set; } = string.Empty;
        public int? TimeZoneId { get; set; }
        public string? ImagePath { get; set; } = string.Empty;
        public string? FinancialSignaturePath { get; set; } = string.Empty;


        public List<GuardianDetailsDto>? GuardianDetailsDto { get; set; }
        public List<PracticeAssignmentDto>? PracticeAssignmentDto { get; set; }
        public List<ReferralSourceDto>? ReferralSourceDto { get; set; }

        public string Action { get; set; }
        public int totalrecords { get; set; }
    }
    public class ReferralSourceDto
    {
        //foreign key
        //  public int ClientId { get; set; }
        //primary key
        public int ReferralId { get; set; }
        public int? ReferralSourceId { get; set; }
        public string? ReferralFullName { get; set; }
        public string? Address { get; set; }
        public string? Organization { get; set; }
        public string? ReferralPhone { get; set; }
        public string? ReferralEmail { get; set; }
    }
    public class PracticeAssignmentDto
    {
        //foreign key
        //  public int ClientId { get; set; }
        //primary key
        public int? PracticeAssignmentId { get; set; }
        public int? PrescribingClinicianId { get; set; }
        public int? TherapistId { get; set; }
        public int? PrimaryLocationId { get; set; }
        public int? PrimaryDiagnosis { get; set; }
    }
    public class GuardianDetailsDto
    {
        public int GuardianId { get; set; }
        public int? ClientId { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleInitail { get; set; }
        public string DOB { get; set; }
        public int? RelationshipId { get; set; }
        public string? Phones { get; set; }
        public string? Email { get; set; }
        public int? Suffix { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
