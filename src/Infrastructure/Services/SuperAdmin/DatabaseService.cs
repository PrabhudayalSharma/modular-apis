using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Dapper;
using Domain.Entities.SuperAdmin;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class DatabaseService : IDatabaseService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DatabaseService> _logger;
        private readonly IMasterRepository<OrganizationDatabaseDetail> _repository;

        public DatabaseService
        (
            IDapperContext dapperContext,
            ICurrentUserService currentUserService,
            ILogger<DatabaseService> logger,
            IMasterRepository<OrganizationDatabaseDetail> repository
        )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _logger = logger;
            _repository = repository;
        }

        public async Task<AppResponse<DatabaseDto>> AddUpdateDatabase(DatabaseDto databaseDto)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                DatabaseDetailId = databaseDto.DatabaseDetailId,
                ServerName = databaseDto.ServerName,
                DatabaseName = databaseDto.DatabaseName,
                UserName = databaseDto.UserName,
                Password = databaseDto.Password,
                ConnectionString = databaseDto.ConnectionString,
                IsCentralised = databaseDto.IsCentralised,
                IpAddress = _currentUserService.IpAddress,
                IsActive = databaseDto.IsActive,
                IsDeleted = databaseDto.IsDeleted,
                action = databaseDto.Action,
                VersionId = 0
            };

            var response = connection.QueryFirstOrDefaultAsync<dynamic>
            (
                "usp_admsavedabasedetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            ).Result;

            int responsems = await Task.FromResult(Convert.ToInt32(response.Status));

            if (responsems == 200)
                return AppResponse.Success(databaseDto, response.Message, HttpStatusCodes.OK);
            else
                return AppResponse.Fail(databaseDto, response.Message, HttpStatusCodes.Forbidden);
        }

        public async Task<PagedResultDto<DatabseResponseDto>> GetAllDataBaseDetails(PageFilterDto request)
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

            var records = await connection.QueryAsync<DatabseResponseDto>
            (
                "usp_admGetdabasedetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();

            var dataBaseResponse = new PagedResultDto<DatabseResponseDto>
            {
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.totalrecords ?? 0,
            };

            return dataBaseResponse;
        }

        public async Task<AppResponse<DatabseResponseDto>> GetDatabaseById(int databaseDetailId)
        {
            using var connection = _dapperContext.CreateMasterConnection();

            var dbParams = new
            {
                DatabaseDetailId = databaseDetailId,
            };

            var response = await connection.QueryFirstOrDefaultAsync<DatabseResponseDto>
            (
                "usp_admGetDatabaseDetailsById",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (response != null)
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        }

        public async Task<AppResponse<string>> SetActiveInactiveDatabase(DatabaseActiveDto request)
        {
            var data = await _repository.GetByIdAsync(request.DatabaseDetailId);

            if (data != null)
            {
                data.IsActive = request.IsActive;
                await _repository.UpdateAsync(data);

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Database {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Success("", $"Database {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);
                }
            }
            else
            {
                return AppResponse.Fail("", $"Database {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
    }
}