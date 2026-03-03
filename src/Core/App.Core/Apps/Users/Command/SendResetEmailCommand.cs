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
    public sealed class SendResetEmailCommand : IRequest<AppResponse>
    {
        public ResetEmailRequestDto ResetEmailRequest { get; set; }
    }

    public sealed class SendResetEmailCommandHandler : IRequestHandler<SendResetEmailCommand, AppResponse>
    {
        private readonly IDapperContext _dapperContext;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;

        public SendResetEmailCommandHandler(
            IDapperContext dapperContext,
            IEmailService emailService,
            IEmailTemplateProvider emailTemplateProvider
            )
        {
            _dapperContext = dapperContext;
            _emailService = emailService;
            _emailTemplateProvider = emailTemplateProvider;
        }

        public async Task<AppResponse> Handle(SendResetEmailCommand request, CancellationToken cancellationToken)
        {
            var dbParams = new
            {
                email = request.ResetEmailRequest.email
            };

            using var connection = _dapperContext
                .CreateOrganizationConnectionByBusinessName(request.ResetEmailRequest.OrgnizationKey);

            var response = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperConstants.usr_GenerateForgotToken,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (response == null)
                return AppResponse.Response(false, "Something went wrong.");

            if (!response.IsSuccess)
                return response;

            var resetLink = $"{request.ResetEmailRequest.reset_link}{request.ResetEmailRequest.OrgnizationKey}:{response.Message}";
            var subject = "Your password reset request";
            var contents = $"Please click on link to reset your password {resetLink}";

            var templateContents = _emailTemplateProvider
                .GetTemplateContents(EmailTemplateOptions.ResetEmailTemplate);

            if (!string.IsNullOrWhiteSpace(templateContents))
            {
                templateContents = templateContents.Replace("{{reset_link}}", resetLink);
                contents = templateContents;
            }

            var options = new EmailOptions
            {
                Body = contents,
                Subject = subject,
                RecipientEmails = new string[]
                {
                    request.ResetEmailRequest.email
                }
            };

            var result = await _emailService.SendEmailAsync(options);

            if (!result)
                return AppResponse.Response(false, "Error while sending an email.");

            return response;
        }
    }
}
