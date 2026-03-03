using App.Common.Models;
using App.Core.Models.Common;
using App.Core.Models.SuperAdmin;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface ISuperUserService
    {
        Task<AppResponse<SuperAdminDto>> AddUpdateDeleteSuperUser(SuperAdminDto superAdminDto);
        Task<PagedResultDto<SuperAdminResponseDto>> GetAllSuperUserDetails(PageFilterDto request);
        Task<AppResponse<SuperAdminResponseDto>> GetSuperUserById(int SuperAdminLoginId);
        Task<SuperUserAuthResponseDto> AuthenticateSuperUser(SuperUserAuthRequestDto model);
        Task<AppResponse> SendResetEmailForSuperUser(SuperUserResetEmailRequestDto model);
        Task<AppResponse<PortalUserDto>> GetSuperUserByForgotToken(string forgotToken);
        Task<AppResponse> ResetSuperUserPassword(SuperUserResetPasswordDto model);
        Task<SuperUserAuthResponseDto> GetSuperUserAuthToken();
        Task<AppResponse> PerformSuperUserLoginInfoLog();
        Task<AppResponse> PerformSuperUserLogout();
    }
}
