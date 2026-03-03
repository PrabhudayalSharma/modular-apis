using App.Common.Models;
using App.Core.Apps.Users.Command;
using App.Core.Apps.Users.Models;
using App.Core.Apps.Users.Query;
using App.Core.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;
        private readonly IMediator _mediator;

        public UsersController(ILogger<UsersController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<bool> KeepAlive()
        {
            return await Task.FromResult(true);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<AuthResponseDto> AuthenticateUser([FromBody] AuthRequestDto model)
        {
            return await _mediator.Send(new AuthenticateUserCommand { AuthRequest = model });
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<AppResponse> SendResetEmail([FromBody] ResetEmailRequestDto model)
        {
            return await _mediator.Send(new SendResetEmailCommand { ResetEmailRequest = model });
        }

        [AllowAnonymous]
        [HttpGet("[action]/{forgot_token}/{organizationKey}")]
        public async Task<PortalUserDto> GetUserByForgotToken(string forgot_token, string organizationKey)
        {
            return await _mediator.Send(new GetUserByForgotTokenQuery
            {
                ForgotToken = forgot_token,
                OrgnizationKey = organizationKey
            });
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<AppResponse> ResetPassword(ResetPasswordDto model)
        {
            return await _mediator.Send(new ResetPasswordCommand
            {
                ResetPassword = model
            });
        }

        [HttpGet("[action]")]
        public async Task<AuthResponseDto> GetAuthToken()
        {
            return await _mediator.Send(new GetAuthTokenQuery());
        }

        [HttpPost("[action]")]
        public async Task<AppResponse> PerformLoginInfoLog()
        {
            return await _mediator.Send(new PerformLoginInfoLogCommand());
        }

        [HttpPost("[action]")]
        public async Task<AppResponse> PerformUserLogout()
        {
            return await _mediator.Send(new PerformUserLogoutCommand());
        }
    }
}
