using App.Common.Attributes;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.Agency.AuditLog;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class SuperAdminLogService : ISuperAdminLogService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMasterRepository<Domain.Entities.SuperAdmin.AuditLogs> _repository;
        private readonly ILogger<SuperAdminLogService> _logger;

        public SuperAdminLogService(IDapperContext dapperContext, ICurrentUserService currentUserService,
             IMasterRepository<Domain.Entities.SuperAdmin.AuditLogs> repository, ILogger<SuperAdminLogService> logger)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<PagedResultDto<AuditLogDto>> GetAuditLogList(PageFilterDto request)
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

            var records = await connection.QueryAsync<AuditLogDto>(
                "adm_GetAuditLogs",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.Select(record =>
            {
                record.Name = $"{record.FirstName} {record.LastName}";
                return record;
            }).ToList();

            var dataBaseResponse = new PagedResultDto<AuditLogDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return dataBaseResponse;
        }

        public async Task<PagedResultDto<LoginLogDto>> GetLoginLogList(PageFilterDto request)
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

            var records = await connection.QueryAsync<LoginLogDto>(
                "adm_GetLoginLogs",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataBaseResponse = new PagedResultDto<LoginLogDto>
            {
                Records = records.ToList(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = records.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return dataBaseResponse;
        }
    }
}
