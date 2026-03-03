using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.AuditLogs;
using App.Core.Models.Agency.AuditLog;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Command
{
    public sealed class PerformLoginInfoLogCommand : IRequest<AppResponse>
    {
    }

    public sealed class PerformLoginInfoLogCommandHandler : IRequestHandler<PerformLoginInfoLogCommand, AppResponse>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly ILoginInfoService _loginInfoService;

        public PerformLoginInfoLogCommandHandler
        (
            ICurrentUserService currentUserService,
            ILoginInfoService loginInfoService
        )
        {
            _currentUserService = currentUserService;
            _loginInfoService = loginInfoService;
        }

        public async Task<AppResponse> Handle(PerformLoginInfoLogCommand request, CancellationToken cancellationToken)
        {
            var model = new LoginInfoDto
            {
                LoginUserId = _currentUserService.UserId.ToString(),
                LoginUserName = _currentUserService.UserEmail,
                LoginUserIP = _currentUserService.IpAddress,
                LoginTime = DateTime.UtcNow,
                LoginStatus = "LoginSuccess",
                LoginAccessFailedCount = 0,
                IsUserLocked = false,
                DeviceId = _currentUserService.DeviceId,
            };

            _ = await _loginInfoService.AddLoginInfo(model);

            return new AppResponse
            {
                IsSuccess = true,
            };
        }
    }
}
