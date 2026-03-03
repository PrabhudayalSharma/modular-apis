using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.Common;
using App.Core.Models.SuperAdmin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class SuperUsersController : ControllerBase
    {
        private readonly ILogger<SuperUsersController> _logger;
        private readonly ISuperUserService _superUserService;

        public SuperUsersController(ILogger<SuperUsersController> logger, ISuperUserService superUserService)
        {
            _logger = logger;
            _superUserService = superUserService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteSuperUser([FromBody] SuperAdminDto superAdminDto)
        {
            var result = await _superUserService.AddUpdateDeleteSuperUser(superAdminDto);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllSuperUserDetails([FromBody] PageFilterDto filter)
        {
            var result = await _superUserService.GetAllSuperUserDetails(filter);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetSuperUserById(int id)
        {
            var result = await _superUserService.GetSuperUserById(id);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<SuperUserAuthResponseDto> AuthenticateSuperUser([FromBody] SuperUserAuthRequestDto model)
        {
            return await _superUserService.AuthenticateSuperUser(model);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<AppResponse> SendResetEmailForSuperUser([FromBody] SuperUserResetEmailRequestDto model)
        {
            return await _superUserService.SendResetEmailForSuperUser(model);
        }

        [AllowAnonymous]
        [HttpGet("[action]/{forgot_token}")]
        public async Task<AppResponse<PortalUserDto>> GetSuperUserByForgotToken(string forgot_token)
        {
            return await _superUserService.GetSuperUserByForgotToken(forgot_token);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<AppResponse> ResetSuperUserPassword(SuperUserResetPasswordDto model)
        {
            return await _superUserService.ResetSuperUserPassword(model);
        }

        [HttpGet("[action]")]
        public async Task<SuperUserAuthResponseDto> GetSuperUserAuthToken()
        {
            return await _superUserService.GetSuperUserAuthToken();
        }

        [HttpPost("[action]")]
        public async Task<AppResponse> PerformSuperUserLoginInfoLog()
        {
            return await _superUserService.PerformSuperUserLoginInfoLog();
        }

        [HttpPost("[action]")]
        public async Task<AppResponse> PerformSuperUserLogout()
        {
            return await _superUserService.PerformSuperUserLogout();
        }
    }
}
