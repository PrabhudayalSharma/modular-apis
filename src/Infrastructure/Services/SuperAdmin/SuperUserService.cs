using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Extensions;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.Common;
using App.Core.Models.SuperAdmin;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class SuperUserService : ISuperUserService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ITokenManager _tokenManager;
        private readonly ICryptoManager _cryptoManager;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;

        public SuperUserService(
            IDapperContext dapperContext,
            ICurrentUserService currentUserService,
            ITokenManager tokenManager,
            ICryptoManager cryptoManager,
            IEmailService emailService,
            IEmailTemplateProvider emailTemplateProvider
            )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _tokenManager = tokenManager;
            _cryptoManager = cryptoManager;
            _emailService = emailService;
            _emailTemplateProvider = emailTemplateProvider;
        }

        public async Task<AppResponse<SuperAdminDto>> AddUpdateDeleteSuperUser(SuperAdminDto superAdminDto)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                user_id = _currentUserService.UserId,
                SuperAdminLoginId = superAdminDto.SuperAdminLoginId,
                FirstName = superAdminDto.FirstName,
                MiddleName = superAdminDto.MiddleName,
                LastName = superAdminDto.LastName,
                UserName = superAdminDto.UserName,
                Password = superAdminDto.Password,
                RoleId = superAdminDto.RoleId,
                PhoneNumber = superAdminDto.PhoneNumber,
                IsBlock = superAdminDto.IsBlock,
                Email = superAdminDto.Email,
                IpAddress = _currentUserService.IpAddress,
                IsActive = superAdminDto.IsActive,
                IsDeleted = superAdminDto.IsDeleted,
                action = superAdminDto.Action,
                IsAuditLogsAccess = superAdminDto.IsAuditLogsAccess,
                IsDatabaseAccess = superAdminDto.IsDatabaseAccess,
                IsFaqListAccess = superAdminDto.IsFaqListAccess,
                IsLoginLogsAccess = superAdminDto.IsLoginLogsAccess,
                IsOrganizationAccess = superAdminDto.IsOrganizationAccess,
                IsOrganizationRequestAccess = superAdminDto.IsOrganizationRequestAccess,
                IsSupportAccess = superAdminDto.IsSupportAccess,
                IsUsersAccess = superAdminDto.IsUsersAccess,
                IsConfigurationsAccess = superAdminDto.IsConfigurationsAccess,
            };

            var response = await connection.QueryFirstOrDefaultAsync<dynamic>
            (
                "usp_admSaveSuperAdminDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            int responsems = Convert.ToInt32(response.Status);

            if (responsems == 200)
                return AppResponse.Success(superAdminDto, response.Message, HttpStatusCodes.OK);
            else
                return AppResponse.Fail(superAdminDto, response.Message, HttpStatusCodes.Forbidden);
        }

        public async Task<PagedResultDto<SuperAdminResponseDto>> GetAllSuperUserDetails(PageFilterDto request)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };

            var records = await connection.QueryAsync<SuperAdminResponseDto>
            (
               DapperMasterConstants.usp_admGetSuperAdmindetails,
               dbParams,
               commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();

            var superAdminResponse = new PagedResultDto<SuperAdminResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.total_record ?? 0,
            };

            return superAdminResponse;
        }

        public async Task<AppResponse<SuperAdminResponseDto>> GetSuperUserById(int SuperAdminLoginId)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                SuperAdminLoginId = SuperAdminLoginId,
            };

            var response = await connection.QueryFirstOrDefaultAsync<SuperAdminResponseDto>
            (
                DapperMasterConstants.usp_admGetSuperAdminById,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (response != null)
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        }

        public async Task<SuperUserAuthResponseDto> AuthenticateSuperUser(SuperUserAuthRequestDto model)
        {
            var dbParams = new
            {
                email = model.email,
                is_password = true
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var portal_user = (
                await connection.QueryFirstOrDefaultAsync<PortalUserDto>
                (
                    DapperMasterConstants.usr_GetSuperUserDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            var notFoundMessage = $"User and password combination {CommonMessageTemplates.NotFound}";

            if (portal_user == null)
                return new SuperUserAuthResponseDto
                {
                    is_success = false,
                    error_message = notFoundMessage,
                };

            var password = model.password;

            // decrypting encrypted password recieved from frontend
            password = _cryptoManager.DecryptText(password);

            if (portal_user.password_hash != password)
                return new SuperUserAuthResponseDto
                {
                    is_success = false,
                    error_message = notFoundMessage,
                };

            var otpToken = await GetOtpTokenAsync(connection, model.email);

            if (!string.IsNullOrWhiteSpace(otpToken))
            {
                await SendOtpEmailAsync(_emailService, _emailTemplateProvider, otpToken, model.email);
                otpToken = _cryptoManager.EncryptText(otpToken);
            }

            var claims = portal_user.GetClaims("SuperAdmin");
            var token = _tokenManager.GenerateTokenFromClaims(claims);

            return new SuperUserAuthResponseDto
            {
                is_success = true,
                message = "User authenticated successfully.",
                auth_token = token,
                otp_token = otpToken,
            };
        }

        public async Task<AppResponse> SendResetEmailForSuperUser(SuperUserResetEmailRequestDto model)
        {
            var dbParams = new
            {
                email = model.email
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var response = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperMasterConstants.usr_GenerateForgotTokenForSuperUser,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (response == null)
                return AppResponse.Response(false, CommonMessageTemplates.SomethingWentWrong);

            if (!response.IsSuccess)
                return response;

            var resetLink = $"{model.reset_link}{response.Message}";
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
                    model.email
                }
            };

            var result = await _emailService.SendEmailAsync(options);

            if (!result)
                return AppResponse.Response(false, "Error while sending an email.");

            return response;
        }

        public async Task<AppResponse<PortalUserDto>> GetSuperUserByForgotToken(string forgotToken)
        {
            var dbParams = new
            {
                forgot_token = forgotToken,
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var portal_user = (
                await connection.QueryFirstOrDefaultAsync<PortalUserDto>
                (
                    DapperMasterConstants.usr_GetSuperUserByForgotToken,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (portal_user == null)
                return AppResponse.Fail(portal_user, $"User {CommonMessageTemplates.NotFound}", HttpStatusCodes.NotFound);

            return AppResponse.Success(portal_user, $"User {CommonMessageTemplates.Found}", HttpStatusCodes.OK);
        }

        public async Task<AppResponse> ResetSuperUserPassword(SuperUserResetPasswordDto model)
        {
            var dbParams = new
            {
                id = model.Id,
                forgot_token = model.ForgotToken,
                new_password = model.NewPassword
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var response = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperMasterConstants.usr_ResetSuperUserPasswordUsingForgotToken,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            return response;
        }

        public async Task<SuperUserAuthResponseDto> GetSuperUserAuthToken()
        {
            var dbParams = new
            {
                email = _currentUserService.UserEmail,
                is_password = false
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var portal_user = (
                await connection.QueryFirstOrDefaultAsync<PortalUserDto>
                (
                    DapperMasterConstants.usr_GetSuperUserDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (portal_user == null)
                return new SuperUserAuthResponseDto
                {
                    is_success = false,
                    error_message = $"User and password combination {CommonMessageTemplates.NotFound}",
                };

            var claims = portal_user.GetClaims("SuperAdmin");
            var token = _tokenManager.GenerateTokenFromClaims(claims);

            return new SuperUserAuthResponseDto
            {
                is_success = true,
                message = "User authenticated successfully.",
                auth_token = token,
            };
        }

        public async Task<AppResponse> PerformSuperUserLoginInfoLog()
        {
            using var connection = _dapperContext.CreateMasterConnection();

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

            await AddSuperAdminLoginInfo(connection, model);

            return new AppResponse
            {
                IsSuccess = true,
            };
        }

        public async Task<AppResponse> PerformSuperUserLogout()
        {
            using var connection = _dapperContext.CreateMasterConnection();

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

            await AddSuperAdminLoginInfo(connection, model);

            return new AppResponse
            {
                IsSuccess = true,
            };
        }

        private static async Task<string> GetOtpTokenAsync(IDbConnection connection, string email)
        {
            var otpParams = new
            {
                email = email
            };

            var result = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperMasterConstants.usr_GenerateOtpTokenForSuperUser,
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

        private static async Task<AppResponse<LoginInfoDto>> AddSuperAdminLoginInfo(IDbConnection connection, LoginInfoDto model)
        {
            var dbParams = new
            {
                Id = model.Id,
                LoginUserId = model.LoginUserId,
                LoginUserName = model.LoginUserName,
                LoginUserIP = model.LoginUserIP,
                LoginTime = model.LoginTime,
                LoginStatus = model.LoginStatus,
                LoginAccessFailedCount = model.LoginAccessFailedCount,
                IsUserLocked = model.IsUserLocked,
                DeviceId = model.DeviceId,
                LogoutTime = model.LogoutTime,
                UserId = model.LoginUserId,
                IpAddress = model.LoginUserIP,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperMasterConstants.usp_admSaveSuperAdminLoginInfo,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            model.Id = result.Data;

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }
    }
}
