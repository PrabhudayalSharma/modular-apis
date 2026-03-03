using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Helpers;
using App.Core.Interfaces.Agency.ClientDetails;
using App.Core.Models.Agency.ClientDetails;
using Dapper;
using Domain.Entities.Patient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.ClientDetails
{
    [TransientService]
    public class ClientInsuranceService : IClientInsuranceService
    {
        private readonly IConfiguration _configuration;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientInsuranceAndSubscriberInfo> _repository;
        private readonly ILogger<ClientInsuranceService> _logger;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ISaveGetFiles _saveGetFiles;

        public ClientInsuranceService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
              IOrganizationRepository<ClientInsuranceAndSubscriberInfo> repository, ILogger<ClientInsuranceService> logger,
             ISitePreferenceService sitePreferenceService, IFileOperationService fileOperationService, ISaveGetFiles saveGetFiles
             )
        {
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _saveGetFiles = saveGetFiles;
        }

        public async Task<AppResponse<ClientInsuranceDto>> AddUpdateClientInsurance(ClientInsuranceDto clientInsuranceDto)
        {
            if (!String.IsNullOrEmpty(clientInsuranceDto.InsuranceFrontImageUrl) && String.IsNullOrEmpty(clientInsuranceDto.InsuranceFrontImageUrlExt))
            {
                clientInsuranceDto.InsuranceFrontImageUrl = _saveGetFiles.SavePatientDocuments(clientInsuranceDto.InsuranceFrontImageUrl, clientInsuranceDto.ClientId);
            }
            else
            {
                clientInsuranceDto.InsuranceFrontImageUrl = clientInsuranceDto.InsuranceFrontImageUrlPath;
            }

            if (!String.IsNullOrEmpty(clientInsuranceDto.InsuranceBackImageUrl) && String.IsNullOrEmpty(clientInsuranceDto.InsuranceBackImageUrlExt))
            {
                clientInsuranceDto.InsuranceBackImageUrl = _saveGetFiles.SavePatientDocuments(clientInsuranceDto.InsuranceBackImageUrl, clientInsuranceDto.ClientId);
            }
            else
            {
                clientInsuranceDto.InsuranceBackImageUrl = clientInsuranceDto.InsuranceBackImageUrlPath;
            }
            var InsuredPersonDetailsDto = XmlSerializerHelper.GetXmlString(clientInsuranceDto.InsuredPersonDetailsDto);

            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                ClientId = clientInsuranceDto.ClientId,
                ClientInsuranceAndSubscriberInfoId = clientInsuranceDto.ClientInsuranceAndSubscriberInfoId,
                InsuranceCompanyName = clientInsuranceDto.InsuranceCompanyName,
                InsuranceCompanyAddress = clientInsuranceDto.InsuranceCompanyAddress,
                InsuranceIssueDate = clientInsuranceDto.InsuranceIssueDate,
                InsuranceGroupName = clientInsuranceDto.InsuranceGroupName,
                InsurancePlanName = clientInsuranceDto.InsurancePlanName,
                InsuranceIdNumber = clientInsuranceDto.InsuranceID,//InsuranceIdNumber
                PrimaryInsuranceNotes = clientInsuranceDto.PrimaryInsuranceNotes,
                IsClientAndInsuredPersonSame = clientInsuranceDto.IsClientAndInsuredPersonSame,
                InsuranceEndDate = clientInsuranceDto.InsuranceEndDate,
                InsuranceID = clientInsuranceDto.InsuranceID,
                InsuranceTypeId = clientInsuranceDto.InsuranceTypeId,
                Copay = clientInsuranceDto.Copay,
                Coinsurance = clientInsuranceDto.Coinsurance,
                Deductible = clientInsuranceDto.Deductible,
                ShowInsuredPerson = clientInsuranceDto.ShowInsuredPerson,
                InsuranceCompanyId = clientInsuranceDto.InsuranceCompanyId,
                InsuranceFrontImageUrl = clientInsuranceDto.InsuranceFrontImageUrl,
                InsuranceBackImageUrl = clientInsuranceDto.InsuranceBackImageUrl,
                InsuredPersonDetailsInsuredPersonId = clientInsuranceDto.InsuredPersonDetailsInsuredPersonId,
                ClientInsurancesInfoClientInsurancesInfoId = clientInsuranceDto.ClientInsurancesInfoClientInsurancesInfoId,
                Action = clientInsuranceDto.ClientInsuranceAndSubscriberInfoId == 0 || clientInsuranceDto.ClientInsuranceAndSubscriberInfoId == null ? "A" : "U",
                ScreenName = clientInsuranceDto.ScreenName,

                xml_clientInsuranceDetails = InsuredPersonDetailsDto,

                VersionId = 0,
                IsActive = clientInsuranceDto.IsActive,
                IsDeleted = clientInsuranceDto.IsDeleted,
                IpAddress = _currentUserService.IpAddress,

            };

            var result = connection.QueryFirstOrDefaultAsync<dynamic>
            (
                "usp_SaveClientInsuranceDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            ).Result;
            int resultStatus = Convert.ToInt32(result.Status);

            if (resultStatus == 200)
            {
                return AppResponse.Success(clientInsuranceDto, result.Message, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(clientInsuranceDto, result.Message, HttpStatusCodes.Forbidden);
            }
        }

        public async Task<AppResponse<ClientInsuranceResponseDto>> GetClientInsurancebyId(int clientid, int InsuranceTypeId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientid,
                InsuranceTypeId = InsuranceTypeId,
            };

            using (var multi = await connection.QueryMultipleAsync(
                              "usp_GetClientInsuranceById",
                              dbParams,
                              commandType: CommandType.StoredProcedure)
                 )
            {

                var response = multi.ReadSingleOrDefault<ClientInsuranceResponseDto>();
                response = response == null ? new ClientInsuranceResponseDto() : response;
                if (!String.IsNullOrEmpty(response.InsuranceFrontImageUrl))
                {
                    response.InsuranceFrontImageUrlPath = response.InsuranceFrontImageUrl;
                    response.InsuranceFrontImageUrlExt = System.IO.Path.GetExtension(response.InsuranceFrontImageUrl);
                    response.InsuranceFrontImageUrl = _saveGetFiles.GetPatientDocuments(response.InsuranceFrontImageUrl, response.ClientId);
                }
                if (!String.IsNullOrEmpty(response.InsuranceBackImageUrl))
                {
                    response.InsuranceBackImageUrlPath = response.InsuranceBackImageUrl;
                    response.InsuranceBackImageUrlExt = System.IO.Path.GetExtension(response.InsuranceBackImageUrl);
                    response.InsuranceBackImageUrl = _saveGetFiles.GetPatientDocuments(response.InsuranceBackImageUrl, response.ClientId);
                }
                response.InsuredPersonDetailsDto = multi.ReadSingleOrDefault<InsuredPersonDetailsDto>();

                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<InsuredPersonResponseDto>> GetInsuredPersonInfoById(int clientid)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientid,
            };

            var response = await connection.QueryFirstOrDefaultAsync<InsuredPersonResponseDto>
            (
                "usp_GetInsuredPersonInfoById",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (response != null)
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);

        }

    }
}
