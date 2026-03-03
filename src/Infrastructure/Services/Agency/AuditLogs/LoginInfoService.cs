using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.AuditLogs;
using App.Core.Models.Agency.AuditLog;
using Dapper;
using System.Data;
using System.Threading.Tasks;

namespace Infrastructure.Services.Organization
{
    [TransientService]
    public class LoginInfoService : ILoginInfoService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public LoginInfoService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<LoginInfoDto>> AddLoginInfo(LoginInfoDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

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
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_orgSaveLoginInfo,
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

        public async Task<AppResponse<LoginInfoDto>> UpdateLoginInfo(LoginInfoDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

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
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "U"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_orgSaveLoginInfo,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }
    }
}