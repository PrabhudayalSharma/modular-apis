using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Apps.Users.Models;
using App.Core.Extensions;
using App.Core.Models.Common;
using Dapper;
using MediatR;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Apps.Users.Command
{
    public sealed class AuthenticateUserCommand : IRequest<AuthResponseDto>
    {
        public AuthRequestDto AuthRequest { get; set; }
    }

    public sealed class AuthenticateUserCommandHandler : IRequestHandler<AuthenticateUserCommand, AuthResponseDto>
    {
        private readonly IDapperContext _dapperContext;
        private readonly ITokenManager _tokenManager;
        private readonly ICryptoManager _cryptoManager;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;

        public AuthenticateUserCommandHandler(
            IDapperContext dapperContext,
            ITokenManager tokenManager,
            ICryptoManager cryptoManager,
            IEmailService emailService,
            IEmailTemplateProvider emailTemplateProvider
            )
        {
            _dapperContext = dapperContext;
            _tokenManager = tokenManager;
            _cryptoManager = cryptoManager;
            _emailService = emailService;
            _emailTemplateProvider = emailTemplateProvider;
        }

        public async Task<AuthResponseDto> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
        {
            var checkPortal = PortalOptionsHelper.IsValidOrSuperAdmin(request.AuthRequest.PortalType);

            if (!checkPortal.isValidPortal || checkPortal.isSuperAdmin)
                return new AuthResponseDto
                {
                    is_success = false,
                    error_message = "Invalid portal selection.",
                };

            var dbParams = new
            {
                email = request.AuthRequest.Email,
                is_password = true,
                user_id = 0
            };

            using var connection = _dapperContext
                .CreateOrganizationConnectionByBusinessName(request.AuthRequest.OrgnizationKey);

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

            if (!PortalOptionsHelper.IsValidPortalForRole(request.AuthRequest.PortalType, portal_user.RoleId ?? 0))
                return new AuthResponseDto
                {
                    is_success = false,
                    error_message = "Invalid portal selection for login.",
                };

            var password = request.AuthRequest.Password;

            // decrypting encrypted password recieved from frontend
            password = _cryptoManager.DecryptText(password);

            if (portal_user.password_hash != password)
                return new AuthResponseDto
                {
                    is_success = false,
                    error_message = "User and password combination not found.",
                };

            var otpToken = await GetOtpTokenAsync(connection, request.AuthRequest.Email);

            if (!string.IsNullOrWhiteSpace(otpToken))
            {
                await SendOtpEmailAsync(_emailService, _emailTemplateProvider, otpToken, request.AuthRequest.Email);
                otpToken = _cryptoManager.EncryptText(otpToken);
            }

            var claims = portal_user.GetClaims(request.AuthRequest.PortalType);
            var token = _tokenManager.GenerateTokenFromClaims(claims);

            return new AuthResponseDto
            {
                is_success = true,
                message = "User authenticated successfully.",
                auth_token = token,
                otp_token = otpToken,
            };
        }

        public static async Task<string> GetOtpTokenAsync(IDbConnection connection, string email)
        {
            var otpParams = new
            {
                email = email
            };

            var result = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperConstants.usr_GenerateOtpToken,
                    otpParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            return result?.Message;
        }

        private static async Task SendOtpEmailAsync(IEmailService emailService, IEmailTemplateProvider emailTemplateProvider, string otpToken, string email)
        {
            var subject = "Your OTP request";
            var contents = $"Your one time password is {otpToken} valid for 15 min only.";

            var templateContents = emailTemplateProvider
                .GetTemplateContents(EmailTemplateOptions.OtpEmailTemplate);

            if (!string.IsNullOrWhiteSpace(templateContents))
            {
                templateContents = templateContents.Replace("{{otpToken}}", otpToken);
                contents = templateContents;
            }

            var options = new EmailOptions
            {
                Body = contents,
                Subject = subject,
                RecipientEmails = new string[]
                {
                    email
                }
            };

            _ = await emailService.SendEmailAsync(options);
        }
    }
}
