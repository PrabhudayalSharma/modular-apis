using System;
using System.Collections.Generic;

namespace App.Core.Models.Patient.BookAppointment
{
    //public class OrgMemberAvailabilityDto
    //{
    //    public int OrganizationId { get; set; }
    //    public int OrgMemberId { get; set; }
    //    public int? LocationId { get; set; }
    //    public string? Location { get; set; }
    //    public List<OrgMemberAvailabilityData> Availabilities { get; set; }
    //}
    //public class OrgMemberAvailabilityData
    //{
    //    public int? OrgMemberAvailabilityId { get; set; }
    //    public int? OrgMemberUserId { get; set; }
    //    public int? DayId { get; set; }
    //    public DateTime? StartTimeUTC { get; set; }
    //    public DateTime? EndTimeUTC { get; set; }
    //    public int? ReasonId { get; set; }
    //    public int? LocationId { get; set; }
    //    public DateTime? Date { get; set; }
    //    public string Duration { get; set; }
    //    public bool IsAvailable { get; set; }
    //}

    public class OrgMemberAvailabilityDto
    {
        public DateTime? AvailabilityStartTime { get; set; }
        public DateTime? AvailabilityEndTime { get; set; }
    }

    public class AvailableSlotDto
    {
        public DateTime SlotStartTime { get; set; }
        public DateTime SlotEndTime { get; set; }
    }

    public class OrgMemberContactInfoLocationResult
    {
        public OrgMemberAvailabilityDto Availability { get; set; }
        public List<AvailableSlotDto> AvailableSlots { get; set; }
    }


}
