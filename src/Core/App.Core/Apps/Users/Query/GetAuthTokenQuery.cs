using App.Common.Constants;
using App.Common.Interfaces;
using App.Core.Apps.Users.Models;
using App.Core.Extensions;
using App.Core.Models.Common;
using Dapper;
using MediatR;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Query
{
    public sealed class GetAuthTokenQuery : IRequest<AuthResponseDto>
    {
    }

    public sealed class GetAuthTokenQueryHandler : IRequestHandler<GetAuthTokenQuery, AuthResponseDto>
    {
        private readonly IDapperContext _dapperContext;
        private readonly ITokenManager _tokenManager;
        private readonly ICurrentUserService _currentUserService;

        public GetAuthTokenQueryHandler(
            IDapperContext dapperContext,
            ITokenManager tokenManager,
            ICurrentUserService currentUserService
            )
        {
            _dapperContext = dapperContext;
            _tokenManager = tokenManager;
            _currentUserService = currentUserService;
        }

        public async Task<AuthResponseDto> Handle(GetAuthTokenQuery request, CancellationToken cancellationToken)
        {
            var dbParams = new
            {
                email = _currentUserService.UserEmail,
                is_password = false
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var portal_user = (
                await connection.QueryFirstOrDefaultAsync<PortalUserDto>
                (
                    DapperConstants.usr_GetUserDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (portal_user == null)
                return new AuthResponseDto
                {
                    is_success = false,
                    error_message = "User and password combination not found.",
                };

            var claims = portal_user.GetClaims(_currentUserService.PortalType);
            var token = _tokenManager.GenerateTokenFromClaims(claims);

            return new AuthResponseDto
            {
                is_success = true,
                message = "User authenticated successfully.",
                auth_token = token,
            };
        }
    }
}
