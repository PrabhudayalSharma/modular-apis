using App.Common.Models;
using App.Core.Models.Agency.Availabilty;
using System.Threading.Tasks;
namespace App.Core.Interfaces.Agency.Availability
{
    public interface IMembersAvailabilityService
    {
        Task<AppResponse<MemberAvailabilityDto>> MemberAddUpdateAvailability(MemberAvailabilityDto agencyMemberAvailabilityDto);
        Task<PagedResultDto<MemberAvailabilityResponseDto>> GetAllMemberAvailability(AllMemberAvailabilityDto memberAvailabilityDto);
        Task<PagedResultDto<MemberAvailabilityResponseDto>> GetMemberAvailabilityById(int AgencyMemberId);
        Task<PagedResultDto<MemberAvailabilityResponseDto>> GetMemberAvailabilityLocationById(DaysAvailability DaysAvailability);
        Task<PagedResultDto<MemberAvailabilityList>> GetMemberAvailabilityListById(DaysAvailability DaysAvailability);
        Task<AppResponse<MemberAvailabilityAndUnAvailability>> GetStaffAvailability(StaffAvailabilityInDateRangeDto request);
        Task<AppResponse<string>> CheckAppointmentAvailability(AppointmentAvailabilityStatusDto request);

    }
}
