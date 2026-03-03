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
    public class MasterLateCancellationPlanService : IMasterLateCancellationPlanService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public MasterLateCancellationPlanService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<MasterLateCancellationPlanDto>> AddMasterLateCancellationPlan(MasterLateCancellationPlanDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PlanId = model.PlanId,
                PlanName = model.PlanName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "A"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveLateCancellationPlan,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            model.PlanId = result.Data;

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<AppResponse<MasterLateCancellationPlanDto>> UpdateMasterLateCancellationPlan(MasterLateCancellationPlanDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PlanId = model.PlanId,
                PlanName = model.PlanName,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "U"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveLateCancellationPlan,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));

            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));
        }

        public async Task<PagedResultDto<MasterLateCancellationPlanDto>> GetMasterLateCancellationPlanList(PageFilterDto model)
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
                await connection.QueryAsync<MasterLateCancellationPlanDto>
                (
                    DapperConstants.usp_admGetLateCancellationPlanList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<MasterLateCancellationPlanDto>
            {
                Records = result,
                PageNumber = model.PageNumber,
                PageSize = model.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,
            };
        }

        public async Task<AppResponse<MasterLateCancellationPlanDto>> GetMasterLateCancellationPlanById(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PlanId = id,
            };

            var result = await connection.QueryFirstOrDefaultAsync<MasterLateCancellationPlanDto>
            (
                DapperConstants.usp_admGetLateCancellationPlanById,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            return AppResponse.Success(result);
        }

        public async Task<AppResponse> DeleteMasterLateCancellationPlan(int id)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PlanId = id,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
                Action = "D"
            };

            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
            (
                DapperConstants.usp_admSaveLateCancellationPlan,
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