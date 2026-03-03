using System;

namespace App.Core.Models.Agency.GroupAssignment
{
    public class GroupAppointmentAttendeesDto
    {
        public int AppointmentId { get; set; }  //appointment
        public int GroupAssignmentId { get; set; }  //group id
        public int GroupRecordAttendanceId { get; set; } = 0; //attendance 
        public int? PatientGroupEnrollmentId { get; set; }  //Group enrollment 
        public int? ClientId { get; set; }
        public string? PatientName { get; set; }
        public int? AttendanceStatusId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class AttendeeFilterDto
    {
        public int AppointmentId { get; set; }
        public int GroupAssignmentId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumn { get; set; }
        public string SortOrder { get; set; } = "ASC";
        public string SearchText { get; set; }
    }

    public class AttendeeResponseDto
    {
        public int AppointmentId { get; set; }  //appointment
        public int GroupAssignmentId { get; set; }  //group id
        public int GroupRecordAttendanceId { get; set; } = 0; //attendance 
        public int? PatientGroupEnrollmentId { get; set; } = 0;  //Group enrollment 
        public int? ClientId { get; set; }
        public string? PatientName { get; set; }
        public int? AttendanceStatusId { get; set; } = 0;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? TotalRecords { get; set; }

    }
}

