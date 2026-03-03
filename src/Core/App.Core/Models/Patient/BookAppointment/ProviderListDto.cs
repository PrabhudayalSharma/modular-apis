using System;
using System.Collections.Generic;

namespace App.Core.Models.Patient.BookAppointment
{
    public class ProviderListDto
    {
        public IList<ProviderListForPatient> ProviderListForPatient { get; set; } = new List<ProviderListForPatient>();
    }

    public class ProviderListForPatient
    {
        public int OrgMemberUserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? CityName { get; set; }
        public string? ZipCode { get; set; }
        public string? DegreeName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? ImageUrl { get; set; }
        public int UserId { get; set; }
        public List<MemberSpeciality> MemberSpecialities { get; set; } = new List<MemberSpeciality>();
        public List<MemberAvailability> MemberAvailabilities { get; set; } = new List<MemberAvailability>();
    }

    public class MemberSpeciality
    {
        public int OrgMemberUserId { get; set; }
        public string? SpecialityName { get; set; }
    }

    public class MemberAvailability
    {
        public int OrgMemberUserId { get; set; }
        public int OrgMemberAvailabilityId { get; set; }
        public int? DayId { get; set; }
        public string? DayName { get; set; } // This is additional, could be mapped separately
        public bool IsAvailable { get; set; }
        public int? LocationId { get; set; }
        public DateTime? AvailabilityDate { get; set; }
    }

}
