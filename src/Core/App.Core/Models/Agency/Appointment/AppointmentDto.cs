using App.Common.Constants;
using System;
using System.Collections.Generic;

namespace App.Core.Models.Agency.Appointment
{
    public class AppointmentDto
    {
    }
    public class ClientAppointmentDto
    {
        public int? ClientId { get; set; }
        public int OrgnizationId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime? StartDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int LocationID { get; set; }
        public int? AppointmentTypeId { get; set; }
        //public int? ClaimsCPTId { get; set; }
        public int? StaffId { get; set; }
        public string? Notes { get; set; }
        public int? ColorId { get; set; }
        public int? statusId { get; set; }
        public bool? isNonPatient { get; set; } = false;
        public Decimal? Fees { get; set; }
        // public bool isTimeChanged { get; set; }
        public string? ModifierId { get; set; }
        public string? ChooseRoom { get; set; }
        public string? ServiceUnit { get; set; }
        public bool? isPaynow { get; set; }
        //  public string? Email { get; set; }
        public bool? isRecurring { get; set; }
        public int? groupId { get; set; }
        public string? Action { get; set; }
        public RecurrencePatternDTO? RecurrencePattern { get; set; }

        public IList<AppointmentTypeAddOnDTO> addOnAppointmentType { get; set; }
    }

    public class AppointmentTypeAddOnDTO
    {
        public int? AppointmentTypeInfoId { get; set; }
        public int? appointmentTypeId { get; set; }
        public string? appointmentType { get; set; }
        public Decimal? Fees { get; set; }
        public string? ModifierId { get; set; }

    }
    public class RecurrencePatternDTO
    {

        public RecurrenceType Type { get; set; } // 0 :days, 1: week                                              
        public List<DayOfWeek>? DaysOfWeek { get; set; }
        public DateTime? EndDate { get; set; } //on date selection
        public int? RepeatPattern { get; set; } // weekly or days
        public int? MaxNumOfAppointments { get; set; }//count of occureneces //after
        public string? EndRecuAppointments { get; set; } //never ,ondate or after
        public string? RecurringMessage { get; set; }
        public int? RecurringAppointmentId { get; set; }

    }

    public class ClientAppointmentRequestDto
    {
        //public int PageNumber { get; set; }
        //public int PageSize { get; set; }
        // public string? SearchText { get; set; }
        public int? OrgnizationId { get; set; }
        public int? MemberId { get; set; }
        public int? LocationId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }

    public class ProviderAndLocationRequest
    {
        public string? ProviderId { get; set; }
        public int? LocationId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }

    }

    public class CheckInClientAppointmentRequest
    {
        public int AppointmentId { get; set; } = 0;
        public int ClientId { get; set; } = 0;
        public int? OrganizationId { get; set; } = 0;
        public bool? IsCheckIn { get; set; } = true;
    }
    public class RemoveAppointmentRequest
    {
        public int ClientId { get; set; } = 0;
        public int AppointmentId { get; set; } = 0;
        public bool? IsRecurring { get; set; } = true;
    }
    public class ClientAppointmentResponse
    {
        public IList<AppointmentResponseDto> AppointmentResponseDto { get; set; }

    }

    public class AppointmentResponseDto
    {

        public int? OrgMemberId { get; set; }
        public int? ClientId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime? StartDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
        public int? PatientId { get; set; }
        public string? PatientName { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int? ClaimsCPTId { get; set; }
        public string? AppointmentTypeName { get; set; }
        public int? StaffId { get; set; }
        public string? StaffName { get; set; }
        public string? Notes { get; set; }
        public string? modifier { get; set; }
        public string? ChoosingRoom { get; set; }
        public int? ColorID { get; set; }
        public string? ColorCode { get; set; }
        public string? ServiceUnit { get; set; }
        public bool IsActive { get; set; }
        public string? Status { get; set; }
        public bool? isNonPatient { get; set; }
        public Decimal? Fees { get; set; }
        public string? ProfileImg { get; set; }
        public bool? isRecurring { get; set; }
        public int? RecurringAppointmentId { get; set; } = null;
        public DateTime? RecurringStartDate { get; set; }
        public TimeSpan Date { get; set; }
        public bool? IsPrimeToBill { get; set; }
        public bool? isCheckIn { get; set; } = false;
        public DateTime? CheckInTime { get; set; }
        public int? duration { get; set; } = null;
        public int? groupId { get; set; }

        public int? StatusId { get; set; }
        public string? TimeZone { get; set; }
        public string clinician { get; set; } = string.Empty;
        public PatientDetails? PatientDetails { get; set; }
        public RecurringDetails? RecurringDetails { get; set; }
        public IList<AppointmentTypeAddOnDTO> AppointmentTypeAdd { get; set; }

    }
    public class AppointmentResponseVM1
    {
        public int? ClientId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime? StartDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int LocationID { get; set; }
        public string? LocationName { get; set; }
        public int? PatientId { get; set; }
        public string? PatientName { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int? ClaimsCPTId { get; set; }
        public string? AppointmentTypeName { get; set; }
        public int? StaffId { get; set; }
        public string? StaffName { get; set; }
        public string? Notes { get; set; }
        public string? modifier { get; set; }
        public string? ChoosingRoom { get; set; }
        public int? ColorID { get; set; }
        public string? ColorCode { get; set; }
        public string? ServiceUnit { get; set; }
        public bool IsActive { get; set; }
        public string? Status { get; set; }
        public bool? isNonPatient { get; set; }
        public Decimal? Fees { get; set; }
        public string? ProfileImg { get; set; }
        public bool? isRecurring { get; set; }
        public int? RecurringAppointmentId { get; set; } = null;
        public DateTime? RecurringStartDate { get; set; }
        public TimeSpan Date { get; set; }
        public bool? IsPrimeToBill { get; set; }
        public bool? isCheckIn { get; set; } = false;
        public DateTime? CheckInTime { get; set; }
        public int? groupId { get; set; }
        public string? timeZone { get; set; }
        public PatientDetails? PatientDetails { get; set; }
        public RecurringDetails? RecurringDetails { get; set; }


    }
    public class PatientDetails
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PreferredName { get; set; }
        public string MRN { get; set; }
        public string? Phone { get; set; }
        public string? ImageUrl { get; set; }
        public string? MiddleInitail { get; set; }
        public int ClientId { get; set; }
    }
    public class RecurringDetails
    {
        public int RecurringScheduleId { get; set; }
        public int? RepeatEvery { get; set; }
        public string? WeekDayNames { get; set; }
        public bool? IsOneDay { get; set; }
        public int? OnTheDay { get; set; }
        public int? OnTheFirst_Second { get; set; }
        public int? OnTheMon_Tue { get; set; }
        public int? OnTheJan_Feb { get; set; }
        public bool? Indefinite { get; set; }
        public DateTime? EndOnDate { get; set; }
        public int? endoccurence { get; set; }
        public int? MaxNoOfAppt { get; set; }
        public int RecurringAppointmentId { get; set; }

    }
    public class ClientVM
    {
        public IList<ClientDto> ClientList { get; set; }
    }
    public class ClientDto
    {
        public int ClientId { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string Mrn { get; set; } = string.Empty;
        public string PreferredName { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
    }

    public class FilterClientDto
    {
        public string text { get; set; }
        public string value { get; set; }
    }
    public class FilterProviderDto
    {
        public string text { get; set; }
        public string value { get; set; }
    }
    public class MemberVM
    {
        public IList<MembersDto> OrgMemberList { get; set; }
    }
    public class MembersDto
    {
        public int OrgMemberId { get; set; }
        public string LastName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
    public class ProgressNoteResponseDto
    {
        public int ProgressNotesId { get; set; }
        public int ProgressNoteTypeId { get; set; }
        public bool IsNoteAvailable { get; set; } = false;
        public int? ProviderId { get; set; }
        public string Status { get; set; }
        public Boolean IsDeleted { get; set; }
        public bool? isCheckIn { get; set; } = false;
    }

    public class MasterRehabilitationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? BodyPartId { get; set; }
        public string BodyPartName { get; set; }
        public decimal TotalRecords { get; set; }
    }

    public class OrgClientReminderVM
    {
        public int AppointmentId { get; set; }
        public string providerName { get; set; }
        public string FacilitiePhone { get; set; }
        public string time { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StartTime { get; set; }
        public int LocationID { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string PrimaryPhone { get; set; } = string.Empty;
        public string? SecondaryPhone { get; set; } = string.Empty;
        public string PreferenceId { get; set; }
        public string PrimaryEmail { get; set; } = string.Empty;
        public string? SecondaryEmail { get; set; } = string.Empty;
        public string PracticePhone { get; set; }
        public bool isSentSMS { get; set; }
        public bool isSentReminderMail { get; set; }

        public string Timezone { get; set; }
    }

    public class Appointment24HoursRequest
    {
        public int AppointmentId { get; set; }
        public int ProviderId { get; set; }
        public int ClientId { get; set; }
        public int ProgressNoteId { get; set; }
        public int ProgressNoteTypeId { get; set; }
        public string? AppointmentStartTime { get; set; }
        public string? AppointmentEndTime { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public int ProgressNoteStatusId { get; set; }
        public string ProgressNoteStatus { get; set; }
        public int LocationId { get; set; }
        public int AppointmentTypeId { get; set; }
        public string? AppointmentType { get; set; }
    }


    public class RequestList
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class AppointmentfilterRequestList
    {
        public IList<RequestList> ClientList { get; set; }
        public IList<RequestList> MemberList { get; set; }
        public IList<RequestList> LocationList { get; set; }
    }

    public class RequestAppointmentRecord
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public int? ClientId { get; set; }
        public int? MemberId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Type { get; set; }

    }
    public class PatientAppointmentRecords
    {
        public int? ClientId { get; set; }
        public int? OrgMemberId { get; set; }
        public string Therapist { get; set; }
        public string ImageUrl { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int? AppointmentId { get; set; }
        public int? OrganizationId { get; set; }
        public int? LocationId { get; set; }
        //   public string Clinician { get; set; }
        public string? CPTCode { get; set; }
        public bool? IsNonPatient { get; set; }
        public bool? IsRecurring { get; set; }
        public int? RecurringAppointmentId { get; set; }
        public string? PreferredName { get; set; }
        public int? UserId { get; set; }

        public string? timeZone { get; set; }
        public bool? isPrimeToBill { get; set; }

        public int? groupId { get; set; }
        public int? totalrecords { get; set; }
    }

    public class StaffAvailabilityCheckRequest
    {
        public int ProviderId { get; set; }
        public DateTime StartDate { get; set; }
        public string StartTime { get; set; }
        public int? LocationId { get; set; } = 0;
        public string? timeZone { get; set; }
        public int? appointmentId { get; set; }

        public int? duration { get; set; }
    }

    public class StaffAvailabilityCheckResponse
    {

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
    public class GroupListResponse
    {

        public int GroupAssignmentId { get; set; }
        public string GroupId { get; set; }
        public string GroupName { get; set; }
        public int PrimaryProviderId { get; set; }
        public int SeconderyProviderId { get; set; }
        public string CPTCode { get; set; }
        public int ApptDuration { get; set; }
        public int LocationId { get; set; }
    }
    public class AppointmentTypeVM
    {
        public int? AppointmentId { get; set; }
    }

    public class AppointmentTypeDto
    {
        public int? AppointmentId { get; set; }
        public List<AppointmentType>? AppointmentType { get; set; }
        public bool? IsRecurring { get; set; } = false;
        public int? RecurringAppointmentId { get; set; }
    }

    public class AppointmentType
    {
        public int AppointmentTypeInfoId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public Decimal? Fees { get; set; }
        public string? ModifierId { get; set; }
    }

    public class LastClientAppointmentDto
    {
        public int? ClientId { get; set; }
        public int OrgnizationId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime? StartDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int LocationID { get; set; }
        public int? PatientId { get; set; }
        public int? AppointmentTypeId { get; set; }
        public int? ClaimsCPTId { get; set; }
        public int? StaffId { get; set; }
        public string? Notes { get; set; }
        public int? ColorId { get; set; }
        public int? statusId { get; set; }
        public bool? isNonPatient { get; set; }
        public Decimal? Fees { get; set; }
        public bool isTimeChanged { get; set; }
        public string? ModifierId { get; set; }
        public string? ChooseRoom { get; set; }
        public string offset { get; set; }
        public string? ServiceUnit { get; set; }
        public bool? isPaynow { get; set; }
        public string? email { get; set; }

    }
}
