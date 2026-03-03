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
    public class MasterTerminationReasonService : IMasterTerminationReasonService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public MasterTerminationReasonService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<MasterTerminationReasonDto>> AddMasterTerminationReason(MasterTerminationReasonDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                TerminationReasonId = model.TerminationReasonId,
                TerminationReasonName = model.TerminationReasonName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveTerminationReason,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            model.TerminationReasonId = result.Data;

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<AppResponse<MasterTerminationReasonDto>> UpdateMasterTerminationReason(MasterTerminationReasonDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                TerminationReasonId = model.TerminationReasonId,
                TerminationReasonName = model.TerminationReasonName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "U"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveTerminationReason,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<PagedResultDto<MasterTerminationReasonDto>> GetMasterTerminationReasonList(PageFilterDto model)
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
                await connection.QueryAsync<MasterTerminationReasonDto>
                (
                    DapperConstants.usp_admGetTerminationReasonList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<MasterTerminationReasonDto>
            {
                Records = result,
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,
            };
        }

        public async Task<AppResponse<MasterTerminationReasonDto>> GetMasterTerminationReasonById(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                TerminationReasonId = id,
            };

            var result = await connection.QueryFirstOrDefaultAsync<MasterTerminationReasonDto>
            (
                DapperConstants.usp_admGetTerminationReasonById,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            return AppResponse.Success(result);
        }

        public async Task<AppResponse> DeleteMasterTerminationReason(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                TerminationReasonId = id,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "D"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveTerminationReason,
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