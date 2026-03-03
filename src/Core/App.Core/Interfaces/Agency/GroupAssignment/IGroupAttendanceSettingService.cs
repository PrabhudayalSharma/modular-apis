using App.Common.Models;
using App.Core.Models.Agency.GroupAssignment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.GroupAssignment
{
    public interface IGroupAttendanceSettingService
    {
        Task<AppResponse<AttendanceSettingRequestDto>> AddUpdateGroupAttendance(AttendanceSettingRequestDto request);
        Task<PagedResultDto<AttendanceSettingResponseDto>> GetAllGroupAttendance(PageFilterDto request, int groupAssesmentId);
        Task<AppResponse<AttendanceSettingResponseDto>> GetAttendanceSettingById(int groupAttendanceSettingId);
        Task<AppResponse<string>> SetActiveInactiveAttendace(ActiveInactiveDto request);
        Task<AppResponse<string>> DeleteGroupAttendance(ActiveInactiveDto request);
        Task<AppResponse<string>> AddUpdateGroupAppointmentAttendees(List<GroupAppointmentAttendeesDto> request);
        Task<PagedResultDto<AttendeeResponseDto>> GetGroupAppointmentAttendees(AttendeeFilterDto request);


    }
}
