using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Agency.ClientDetails;
using App.Core.Models.Patient.Consents;
using Dapper;
using Domain.Entities.Patient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class PatientConsentService : IPatientConsentService
    {
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<Consents> _repository;
        private readonly ILogger<PatientConsentService> _logger;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ISaveGetFiles _saveGetFiles;

        public PatientConsentService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<Consents> repository, ILogger<PatientConsentService> logger,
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

        public async Task<AppResponse<PatientConsentDto>> AddPatientConsents(PatientConsentDto patientConsentDto)
        {

            if (!String.IsNullOrEmpty(patientConsentDto.ConsentFormSignature))
            {
                patientConsentDto.ConsentFormSignature = _saveGetFiles.SavePatientDocuments(patientConsentDto.ConsentFormSignature, patientConsentDto.ClientId);
                patientConsentDto.SignOn = DateTime.UtcNow;
            }

            var newConsent = new Consents
            {

                ClientId = patientConsentDto.ClientId,
                FormTypeId = (int)patientConsentDto.ConsentFormGroupId,
                GuardianId = patientConsentDto.GuardianId,
                Signature = patientConsentDto.ConsentFormSignature,
                SignOn = patientConsentDto.SignOn,
                Status = patientConsentDto.Status,
                //GuardianName = _cryptoManager.EncryptText($"{patientConsentDto.GuardianName}"),   
                //EmergencyContactAddress = _cryptoManager.EncryptText($"{patientConsentDto.EmergencyContactAddress}"),
                //EmergencyContactId = patientConsentDto.EmergencyContactId
            };

            await _repository.AddAsync(newConsent);

            return AppResponse.Success(patientConsentDto, ConsentsStatus.ConsentSubmitted, HttpStatusCodes.OK);

        }


        public async Task<AppResponse<List<Consents>>> GetAllConsentStatus(int clientId)
        {
            var consentDetails = await _repository.ListAsync(x => x.IsActive && !x.IsDeleted && x.ClientId == clientId);

            if (consentDetails != null && consentDetails.Any())
            {

                return AppResponse.Success(consentDetails.ToList(), CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }

            return AppResponse.Success(new List<Consents>(), CommonMessageTemplates.NotFound, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<ConsentResponseDto>> GetConsentById(int clientId, int formTypeId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientId,
                FormTypeId = formTypeId,
            };

            var response = await connection.QueryFirstOrDefaultAsync<ConsentResponseDto>
             (
                 "[usp_GetClientConsentById]",
                 dbParams,
                 commandType: CommandType.StoredProcedure
             );

            if (response != null)
            {
                if (!String.IsNullOrEmpty(response.Signature))
                {

                    response.Signature = _saveGetFiles.GetPatientDocuments(response.Signature, response.ClientId);
                }
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }


            return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);

        }

        public async Task<AppResponse<PatientConsentDetailsDto>> GetConsentPatientDetails(int clientId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientId,
            };

            using (var multi = await connection.QueryMultipleAsync(
                              "[usp_GetClientConsentDetails]",
                              dbParams,
                              commandType: CommandType.StoredProcedure)
                 )
            {
                var response = multi.ReadSingleOrDefault<PatientConsentDetailsDto>();
                if (!String.IsNullOrEmpty(response.ImageUrl))
                {
                    response.ImageUrl = _saveGetFiles.GetPatientDocuments(response.ImageUrl, clientId);
                }
                response = response == null ? new PatientConsentDetailsDto() : response;
                response.GuardianDetailsDto = multi.Read<GuardianDetailsDto>().ToList();
                response.ClientsContactInfoDto = multi.Read<ClientsContactInfoDto>().ToList();

                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }

        }

    }






}

