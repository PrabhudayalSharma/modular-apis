using App.Common.Attributes;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.AuditLog;
using Dapper;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class AuditLogService : IAuditLogService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<Domain.Entities.Organization.AuditLogs> _repository;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<Domain.Entities.Organization.AuditLogs> repository, ILogger<AuditLogService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<PagedResultDto<AuditLogDto>> GetAuditLogList(PageFilterDto request)
        {

            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                OrganizationId = _currentUserService.OrganizationId,
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };

            var records = await connection.QueryAsync<AuditLogDto>(
                "org_GetAuditLogs",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.Select(record =>
            {
                record.Name = $"{record.FirstName} {record.LastName}";
                //record.LogDate= record.LogDate.ToUniversalTime();
                TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(record.UserTimeZone);
                record.LogDate = TimeZoneInfo.ConvertTimeFromUtc(record.LogDate, timeZone);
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
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };

            var records = await connection.QueryAsync<LoginLogDto>(
                "org_GetLoginLogs",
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