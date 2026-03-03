using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Dapper;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Master
{
    [TransientService]
    public class MasterModifiersService : IMasterModifiersService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public MasterModifiersService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<MasterModifiersDto>> AddMasterModifiers(MasterModifiersDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ModifierId = model.ModifierId,
                ModifierName = model.ModifierName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveModifiers,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            model.ModifierId = result.Data;

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<AppResponse<MasterModifiersDto>> UpdateMasterModifiers(MasterModifiersDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ModifierId = model.ModifierId,
                ModifierName = model.ModifierName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "U"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveModifiers,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<PagedResultDto<MasterModifiersDto>> GetMasterModifiersList(PageFilterDto model)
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
                await connection.QueryAsync<MasterModifiersDto>
                (
                    DapperConstants.usp_admGetModifiersList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<MasterModifiersDto>
            {
                Records = result,
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,
            };
        }

        public async Task<AppResponse<MasterModifiersDto>> GetMasterModifiersById(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ModifierId = id,
            };

            var result = await connection.QueryFirstOrDefaultAsync<MasterModifiersDto>
            (
                DapperConstants.usp_admGetModifiersById,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            return AppResponse.Success(result);
        }

        public async Task<AppResponse> DeleteMasterModifiers(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ModifierId = id,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "D"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveModifiers,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Response(false, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }
    }
}