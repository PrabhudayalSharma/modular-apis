using App.Common.Models;
using App.Core.Models.Agency.Appointment;
using System.Threading.Tasks;
namespace App.Core.Interfaces.Agency.Appointment
{
    public interface IAppointmentService
    {
        Task<AppResponse<ClientAppointmentDto>> AddUpdateClientAppointment(ClientAppointmentDto clientAppointmentDto);
        Task<AppResponse<ClientAppointmentResponse>> GetAllClientAppointmentDetails(ClientAppointmentRequestDto request);
        Task<AppResponse<AppointmentResponseDto>> GetClientByAppointmentId(int ClientAppointmentId);
        Task<AppResponse<string?>> DeleteAgencyClientAppointment(RemoveAppointmentRequest request);
        Task<PagedResultDto<ClientDto>> GetClientList(int? ProviderId, int? ClientId, string searchText = "");
        Task<PagedResultDto<FilterClientDto>> FilterClientList(int? ProviderId, int? ClientId, string searchText = "");
        Task<PagedResultDto<MembersDto>> GetMemberList(string searchText = "", string? ids = "");
        Task<AppResponse<ProgressNoteResponseDto>> GetProgressNoteByAppointmentId(int AppointmentId);
        Task<AppResponse<int>> EnablePrgressNote(int ProgressNoteId, string Screen);
        Task<AppResponse<MasterRehabilitationModel>> ReminderToPatientsBeforetwoDayOfAppointment(int OrganizationId);// MasterRehabilitationModel masterRehabilitationModel);
        Task<AppResponse<string>> PrimeToBillAppointment(int AppointmentId);
        Task<PagedResultDto<Appointment24HoursRequest>> Get24HourPendingAppointment(int ClientId);
        Task<AppResponse<CheckInClientAppointmentRequest>> CheckInClientAppointment(CheckInClientAppointmentRequest checkInClientAppointmentRequest);

        Task<AppResponse<AppointmentfilterRequestList>> GetListByLoginForAppointment();

        Task<PagedResultDto<PatientAppointmentRecords>> GetAppointmentRecords(RequestAppointmentRecord request);

        Task<PagedResultDto<StaffAvailabilityCheckResponse>> CheckStaffAvailability(StaffAvailabilityCheckRequest request);

        Task<PagedResultDto<GroupListResponse>> GetGroupList();

        Task<AppResponse<string>> AddUpdateAppointmentType(AppointmentTypeDto AppointmentTypeDtos);
        Task<PagedResultDto<AppointmentType>> GetAppointmentTypeList(AppointmentTypeVM request);
        //Task<AppResponse<LastClientAppointmentDto>> GetLastAppointmentById(int patientId, string offset, int GroupId);

    }
}
