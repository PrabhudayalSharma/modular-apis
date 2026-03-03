using App.Common.Constants;
using App.Common.Exceptions;
using App.Common.Interfaces;
using App.Core.Models.Common;
using Dapper;
using MediatR;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Query
{
    public class GetUserByForgotTokenQuery : IRequest<PortalUserDto>
    {
        public string ForgotToken { get; set; }
        public string OrgnizationKey { get; set; }
    }

    public class GetUserByForgotTokenQueryHandler : IRequestHandler<GetUserByForgotTokenQuery, PortalUserDto>
    {
        private readonly IDapperContext _dapperContext;

        public GetUserByForgotTokenQueryHandler(IDapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<PortalUserDto> Handle(GetUserByForgotTokenQuery request, CancellationToken cancellationToken)
        {
            var dbParams = new
            {
                forgot_token = request.ForgotToken,
            };

            using var connection = _dapperContext
                .CreateOrganizationConnectionByBusinessName(request.OrgnizationKey);

            var portal_user = (
                await connection.QueryFirstOrDefaultAsync<PortalUserDto>
                (
                    DapperConstants.usr_GetUserByForgotToken,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (portal_user == null)
                throw new UserDefinedException("User not found for forgot token.");

            return portal_user;
        }
    }
}
