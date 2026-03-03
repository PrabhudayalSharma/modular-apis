using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Master
{
    [TransientService]
    public class RolesService : IRolesService
    {
        private static readonly string _VALID_CODE_KEY_CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public RolesService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<RolesDto>> AddRoles(RolesDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                CodeKey = GetCodeKey(model.RoleName),// model.CodeKey,
                IsSystem = model.IsSystem,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveRoles,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            model.RoleId = result.Data;

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<AppResponse<RolesDto>> UpdateRoles(RolesDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                CodeKey = GetCodeKey(model.RoleName),// model.CodeKey,
                IsSystem = model.IsSystem,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "U"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveRoles,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<PagedResultDto<RolesDto>> GetRolesList(PageFilterDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                SortColumn = model.SortColumn,
                SortOrder = model.SortOrder,
                SearchText = model.SearchText,
            };

            var result = (
                await connection.QueryAsync<RolesDto>
                (
                    DapperConstants.usp_admGetRolesList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<RolesDto>
            {
                Records = result,
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,
            };
        }

        public async Task<AppResponse<RolesDto>> GetRolesById(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                RoleId = id,
            };

            var result = await connection.QueryFirstOrDefaultAsync<RolesDto>
            (
                DapperConstants.usp_admGetRolesById,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            return AppResponse.Success(result);
        }

        public async Task<AppResponse> DeleteRoles(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                RoleId = id,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "D"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveRoles,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Response(false, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        private static string GetCodeKey(string roleName)
        {
            var tokens = new List<char>();

            for (int x = 0; x < roleName.Length; x++)
            {
                var currentChar = roleName[x];

                if (_VALID_CODE_KEY_CHARS.Contains(currentChar))
                    tokens.Add(currentChar);
            }

            return string.Join("", tokens);
        }
    }
}