using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Payers;
using Dapper;
using Domain.Entities.Claim;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class PayersService : IPayersService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<InsuranceCompanies> _repository;
        private readonly ILogger<PayersService> _logger;

        public PayersService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<InsuranceCompanies> repository, ILogger<PayersService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<InsuranceCompaniesDto>> AddUpdateDeletePayerInfo(InsuranceCompaniesDto request)
        {
            InsuranceCompanies insuranceCompanies = null;
            if (request.InsuranceCompanyId == 0)
            {
                insuranceCompanies = new InsuranceCompanies()
                {
                    OrganizationId = request.OrganizationId,
                    Name = request.Name,
                    InsuranceType = request.InsuranceType,
                    AdditionalClaimInfo = request.AdditionalClaimInfo,
                    TPLCode = request.TPLCode,
                    Address = request.Address,
                    City = request.City,
                    State = (int)request.State,
                    Fax = request.Fax,
                    TaxId = request.TaxId,
                    Zip = request.Zip,
                    Phone = request.Phone,
                    Email = request.Email,
                    CarrierPayerID = request.CarrierPayerID,
                    AcceptAssignment = request.AcceptAssignment,
                    DisplayInPatientPortal = request.DisplayInPatientPortal,
                    IsActive = request.IsActive,
                    IsDeleted = request.IsDeleted,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress
                };
                await _repository.AddAsync(insuranceCompanies);
                return AppResponse.Success(request, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                insuranceCompanies = await _repository.FirstOrDefaultAsync(x => x.InsuranceCompanyId == request.InsuranceCompanyId);

                if (request.IsDeleted == true)
                {
                    await _repository.DeleteAsync(insuranceCompanies);
                    return AppResponse.Success(request, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }

                insuranceCompanies.OrganizationId = request.OrganizationId;
                insuranceCompanies.Name = request.Name;
                insuranceCompanies.InsuranceType = request.InsuranceType;
                insuranceCompanies.AdditionalClaimInfo = request.AdditionalClaimInfo;
                insuranceCompanies.TPLCode = request.TPLCode;
                insuranceCompanies.Address = request.Address;
                insuranceCompanies.City = request.City;
                insuranceCompanies.State = request.State;
                insuranceCompanies.Fax = request.Fax;
                insuranceCompanies.TaxId = request.TaxId;
                insuranceCompanies.Zip = request.Zip;
                insuranceCompanies.Phone = request.Phone;
                insuranceCompanies.Email = request.Email;
                insuranceCompanies.CarrierPayerID = request.CarrierPayerID;
                insuranceCompanies.AcceptAssignment = request.AcceptAssignment;
                insuranceCompanies.DisplayInPatientPortal = request.DisplayInPatientPortal;
                insuranceCompanies.IsActive = request.IsActive;
                insuranceCompanies.IsDeleted = request.IsDeleted;

                await _repository.UpdateAsync(insuranceCompanies);
                return AppResponse.Success(request, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<InsuranceCompaniesResponseDto>> GetAllPayerInfoDetails(int OrgId, PageFilterDto filter)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = filter.PageNumber,
                pageSize = filter.PageSize,
                sortColumn = filter.SortColumn,
                sortOrder = filter.SortOrder,
                searchText = filter.SearchText,
                OrganizationId = OrgId
            };

            var records = await connection.QueryAsync<InsuranceCompaniesResponseDto>(
                "usp_admGetAllPayerInfoDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<InsuranceCompaniesResponseDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.total_record ?? 0,
            };
            return dataBaseResponse;
        }

        //Listing in dropdown
        public async Task<PagedResultDto<InsuranceCompaniesResponseDto>> GetPayerList()
        {

            var result = await _dbContext.Set<InsuranceCompanies>().AsNoTracking().Where(x => !x.IsDeleted && x.OrganizationId == _currentUserService.OrganizationId).Select(data => new InsuranceCompaniesResponseDto()
            {
                InsuranceCompanyId = data.InsuranceCompanyId,
                OrganizationId = data.OrganizationId,
                Name = data.Name,
                InsuranceType = data.InsuranceType,
                Address = data.Address,
                City = data.City,
                State = data.State,
                Fax = data.Fax,
                TaxId = data.TaxId,
                Zip = data.Zip,
                Phone = data.Phone,
                Email = data.Email,
                CarrierPayerID = data.CarrierPayerID,
                AcceptAssignment = data.AcceptAssignment,
                DisplayInPatientPortal = data.DisplayInPatientPortal,
                IsActive = data.IsActive,
            }).ToListAsync();

            return new PagedResultDto<InsuranceCompaniesResponseDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public async Task<AppResponse<InsuranceCompaniesResponseDto>> GetPayerInfoById(int insuranceCompanyId)
        {
            var payers = await _repository.FirstOrDefaultAsync(x => x.InsuranceCompanyId == insuranceCompanyId);

            if (payers == null || payers.IsDeleted)
            {
                return AppResponse.Fail<InsuranceCompaniesResponseDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var payersDto = payers.Adapt<InsuranceCompaniesResponseDto>();

            return AppResponse.Success(payersDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<string>> SetActiveInactivePayer(SetActiveInactivePayer request)
        {
            var data = _dbContext.Set<InsuranceCompanies>().Where(x => x.InsuranceCompanyId == request.InsuranceCompanyId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                data.IsActive = request.IsActive;
                _dbContext.Set<InsuranceCompanies>().Update(data);
                await _dbContext.SaveChangesAsync();

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Payer {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);

                }
                else
                {
                    return AppResponse.Success("", $"Payer {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);

                }
            }
            else
            {
                return AppResponse.Fail("", $"Payer {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
    }
}
