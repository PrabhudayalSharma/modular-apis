using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.AuditLogs;
using App.Core.Interfaces.Communication;
using App.Core.Models.Agency.AuditLog;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Command
{
    public sealed class PerformUserLogoutCommand : IRequest<AppResponse>
    {
    }

    public sealed class PerformUserLogoutCommandHandler : IRequestHandler<PerformUserLogoutCommand, AppResponse>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IChatConnectedUserService _chatConnectedUserService;
        private readonly IChatHubService _chatHubService;
        private readonly ILoginInfoService _loginInfoService;

        public PerformUserLogoutCommandHandler
        (
            ICurrentUserService currentUserService,
            IChatConnectedUserService chatConnectedUserService,
            IChatHubService chatHubService,
            ILoginInfoService loginInfoService
        )
        {
            _currentUserService = currentUserService;
            _chatConnectedUserService = chatConnectedUserService;
            _chatHubService = chatHubService;
            _loginInfoService = loginInfoService;
        }

        public async Task<AppResponse> Handle(PerformUserLogoutCommand request, CancellationToken cancellationToken)
        {
            var model = new LoginInfoDto
            {
                LoginUserId = _currentUserService.UserId.ToString(),
                LoginUserName = _currentUserService.UserEmail,
                LoginUserIP = _currentUserService.IpAddress,
                LogoutTime = DateTime.UtcNow,
                LoginStatus = "LogoutSuccess",
                LoginAccessFailedCount = 0,
                IsUserLocked = false,
                DeviceId = _currentUserService.DeviceId,
            };

            _ = await _loginInfoService.AddLoginInfo(model);

            var list = await _chatConnectedUserService.GetActiveUserConnections(_currentUserService.UserId, _currentUserService.DeviceId);
            await _chatHubService.LogoutActiveConnections(list);

            return new AppResponse
            {
                IsSuccess = true,
            };
        }
    }
}
