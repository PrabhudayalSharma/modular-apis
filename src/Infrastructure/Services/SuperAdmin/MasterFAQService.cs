using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Dapper;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class MasterFAQService : IMasterFAQService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        public MasterFAQService(
          IDapperContext dapperContext,
          ICurrentUserService currentUserService
          )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<AppResponse<MasterFAQDto>> AddUpdateDeleteFAQS(MasterFAQDto request)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                userId = _currentUserService.UserId,
                MasterFAQId = request.MasterFAQId,
                Question = request.Question,
                Answer = request.Answer,
                IpAddress = _currentUserService.IpAddress,
                IsActive = request.IsActive,
                Action = request.Action
            };

            var response = await connection.QueryFirstOrDefaultAsync<dynamic>
            (
                "dbo.usp_admSaveFaqDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            Boolean responsems = response.IsSuccess;

            if (responsems)
                return AppResponse.Success(request, response.Message, HttpStatusCodes.OK);
            else
                return AppResponse.Fail(request, response.Message, HttpStatusCodes.Forbidden);
        }

        public async Task<PagedResultDto<MasterFAQResponseDto>> GetAllFAQList(PageFilterDto request)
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
            var records = await connection.QueryAsync<MasterFAQResponseDto>(
               "dbo.usp_admGetFaqList",
               dbParams,
               commandType: CommandType.StoredProcedure
           );
            var dataList = records.ToList();
            var masterFAQResponse = new PagedResultDto<MasterFAQResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecord ?? 0,
            };
            return masterFAQResponse;
        }
    }
}
