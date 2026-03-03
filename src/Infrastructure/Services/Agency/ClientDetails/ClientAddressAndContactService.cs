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
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.ClientDetails
{
    [TransientService]
    public class ClientAddressAndContactService : IClientAddressAndContactService
    {
        private readonly IConfiguration _configuration;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientAddressContactInfo> _repository;
        private readonly ILogger<ClientAddressAndContactService> _logger;


        public ClientAddressAndContactService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
              IOrganizationRepository<ClientAddressContactInfo> repository, ILogger<ClientAddressAndContactService> logger
             )
        {
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
        }

        public async Task<AppResponse<ClientAddressContactDto>> AddUpdateClientAddressAndContactInfo(ClientAddressContactDto clientAddressAndContctDto)
        {

            var clientsContactInfoDetails = XmlSerializerHelper.GetXmlString(clientAddressAndContctDto.ClientsContactInfoDto);

            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                ClientId = clientAddressAndContctDto.ClientId,
                ClientAddressContactInfoId = clientAddressAndContctDto.ClientAddressContactInfoId,
                PrimaryAddress = clientAddressAndContctDto.PrimaryAddress,
                AptOrUnit = clientAddressAndContctDto.AptOrUnit,
                CityName = clientAddressAndContctDto.CityName,
                StateId = clientAddressAndContctDto.StateId,
                ZipCode = clientAddressAndContctDto.ZipCode,
                PrimaryAction = clientAddressAndContctDto.ClientAddressContactInfoId == 0 || clientAddressAndContctDto.ClientAddressContactInfoId == null ? "A" : "U",

                ClientMailingAddressId = clientAddressAndContctDto.ClientsMailingAddressDto.ClientMailingAddressId,
                MailingAddress = clientAddressAndContctDto.ClientsMailingAddressDto.MailingAddress,
                MailingAptOrUnit = clientAddressAndContctDto.ClientsMailingAddressDto.MailingAptOrUnit,
                MailingCityName = clientAddressAndContctDto.ClientsMailingAddressDto.MailingCityName,
                MailingStateId = clientAddressAndContctDto.ClientsMailingAddressDto.MailingStateId,
                MailingZipCode = clientAddressAndContctDto.ClientsMailingAddressDto.MailingZipCode,
                Mailingaction = clientAddressAndContctDto.ClientsMailingAddressDto.ClientMailingAddressId == 0 || clientAddressAndContctDto.ClientsMailingAddressDto.ClientMailingAddressId == null ? "A" : "U",
                SameAsPrimaryAddress = clientAddressAndContctDto.ClientsMailingAddressDto.SameAsPrimaryAddress,

                xml_clientsContactInfoDetails = clientsContactInfoDetails,

                ScreenName = clientAddressAndContctDto.ScreenName,
                VersionId = 0,
                IsActive = clientAddressAndContctDto.IsActive,
                IsDeleted = clientAddressAndContctDto.IsDeleted,
                IpAddress = _currentUserService.IpAddress,

            };

            //[usp_SaveClientAddressContactDetailsTemp]
            var result = connection.QueryFirstOrDefaultAsync<dynamic>(
                        "usp_SaveClientAddressContactDetails",
                        dbParams,
                        commandType: CommandType.StoredProcedure
                    ).Result;
            int resultStatus = Convert.ToInt32(result.Status);

            if (resultStatus == 200)
            {
                return AppResponse.Success(clientAddressAndContctDto, result.Message, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(clientAddressAndContctDto, result.Message, HttpStatusCodes.Forbidden);
            }
        }

        public async Task<AppResponse<ClientAddressContactDto>> GetClientAddressContactInfoById(int clientid)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientid,
            };

            using (
                var multi = await connection.QueryMultipleAsync(
                              "usp_GetClientAddressContactInfoById",
                              dbParams,
                              commandType: CommandType.StoredProcedure)
                  )
            {

                var response = multi.ReadSingleOrDefault<ClientAddressContactDto>();
                response = response == null ? new ClientAddressContactDto() : response;

                response.ClientsMailingAddressDto = multi.ReadSingleOrDefault<ClientsMailingAddressDto>();
                response.ClientsContactInfoDto = multi.Read<ClientsContactInfoDto>().ToList();
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            }

        }
    }
}
