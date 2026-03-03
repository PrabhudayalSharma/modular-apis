using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency.Availabilty
{
    public class MemberAvailabilityDto
    {
        public int OrgMemberUserId { get; set; }
        public int? OrgFacilitySetupId { get; set; } = 3;
        public List<DayModel> DayAvailabilities { get; set; }
        public List<Availability>? Availabilities { get; set; }
        public List<Availability>? UnAvailabilities { get; set; }

    }
    public class DayModel
    {
        public int? OrgMemberAvailabilityId { get; set; }
        public int? OrgMemberUserId { get; set; }
        public int OrganizationId { get; set; }
        public string? Location { get; set; }
        public int? DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? ReasonId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? EndDate { get; set; }
        public string Duration { get; set; } = "";
        //true for availability and false for unavailability
        public bool isAvailable { get; set; }
        public string type { get; set; }
        public string DayName { get; set; } = "";

        public int? ArrayNo { get; set; }

    }
    public class Availability
    {
        public int? OrgMemberAvailabilityId { get; set; }
        public int? OrgMemberUserId { get; set; }
        public int OrganizationId { get; set; }
        public string? Location { get; set; }
        public int? DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? ReasonId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? EndDate { get; set; }
        public string Duration { get; set; }
        //true for availability and false for unavailability
        public bool isAvailable { get; set; }
        public string type { get; set; }
        public string DayName { get; set; }
        public int? ArrayNo { get; set; }
    }

    public class MemberAvailabilityResponse
    {
        public IList<MembersAvailability> MembersAvailabilities { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
    }

    public class MemberAvailabilityResponseDto
    {

        public int? OrgMemberAvailabilityId { get; set; }
        public int? OrgMemberUserId { get; set; }
        public int OrganizationId { get; set; }
        public string? Location { get; set; }
        public int? DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? ReasonId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? EndDate { get; set; }
        public string Duration { get; set; }
        //true for availability and false for unavailability
        public bool isAvailable { get; set; }
        public string type { get; set; }
        public string DayName { get; set; }

        public int? ArrayNo { get; set; }
        public string minTime { get; set; }
        public string maxTime { get; set; }
    }
    public class MembersAvailability
    {
        public int OrganizationId { get; set; }
        public int OrgMemberId { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public List<MemberAvailabilityData> Availabilities { get; set; }
        public List<MemberAvailabilityData> Unavailabilities { get; set; }
    }
    public class MemberAvailabilityData
    {

        public int? OrgMemberAvailabilityId { get; set; }
        public int? OrgMemberUserId { get; set; }
        public int? DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? ReasonId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? Date { get; set; }
        public string Duration { get; set; }
        //true for availability and false for unavailability
        public bool isAvailable { get; set; }
    }



    public class MemberAvailabilityList
    {
        public int? DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public bool isAvailable { get; set; }
    }

    public class MemberAvailabilityAndUnAvailability
    {
        public List<MemberAvailabilityVm> Availabilities { get; set; }
        public List<MemberAvailabilityVm> UnAvailabilities { get; set; }
        public List<MemberAvailabilityVm> DaysAvailability { get; set; } = new List<MemberAvailabilityVm>();

    }

    public class MemberAvailabilityVm
    {
        public int ProviderId { get; set; }
        public int? DayId { get; set; }
        public string? DayName { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? LocationId { get; set; }
    }

    //public class MemberUnAvailabilityVm
    //{
    //    public int ProviderId { get; set; }
    //    public int? DayId { get; set; }
    //    public string? DayName { get; set; }
    //    public DateTime Date { get; set; }
    //    public string StartTime { get; set; }
    //    public string EndTime { get; set; }
    //    public int? LocationId { get; set; }
    //}
    //public class MemberDaysAvailabilityVm
    //{
    //    public int ProviderId { get; set; }
    //    public int? DayId { get; set; }
    //    public string? DayName { get; set; }
    //    public string StartTime { get; set; }
    //    public string EndTime { get; set; }
    //    public int? LocationId { get; set; }
    //}

    public class DaysAvailability
    {
        public int ProviderId { get; set; }
        public int? LocationId { get; set; } = 0;
    }

    public class AppointmentAvailableResponse
    {
        public int providerId { get; set; }
        public bool isValidTime { get; set; }
        public string Message { get; set; }
    }
    public class AppointmentAvailabilityStatusDto
    {
        public int providerId { get; set; }
        public DateTime Date { get; set; }
        public string startTime { get; set; }
        public string EndTime { get; set; }
        public int LocationId { get; set; }
        public string Timezone { get; set; }

    }

    public class StaffAvailabilityInDateRangeDto
    {
        public string StaffId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? LocationId { get; set; } = 0;
    }

    public class AllMemberAvailabilityDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }
    }
}
