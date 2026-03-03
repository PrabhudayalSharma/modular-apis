using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Apps.Users.Models;
using Dapper;
using MediatR;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Command
{
    public sealed class ResetPasswordCommand : IRequest<AppResponse>
    {
        public ResetPasswordDto ResetPassword { get; set; }
    }

    public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, AppResponse>
    {
        private readonly IDapperContext _dapperContext;

        public ResetPasswordCommandHandler(IDapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<AppResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var dbParams = new
            {
                id = request.ResetPassword.Id,
                forgot_token = request.ResetPassword.ForgotToken,
                new_password = request.ResetPassword.NewPassword
            };

            using var connection = _dapperContext
                .CreateOrganizationConnectionByBusinessName(request.ResetPassword.OrgnizationKey);

            var response = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperConstants.usr_ResetPasswordUsingForgotToken,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            return response;
        }
    }
}
