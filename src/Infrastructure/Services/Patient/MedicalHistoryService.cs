using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.MedicalHistory;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class MedicalHistoryService : IMedicalHistoryService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<MedicalHistory> _repository;
        private readonly ILogger<MedicalHistoryService> _logger;

        public MedicalHistoryService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<MedicalHistory> repository, ILogger<MedicalHistoryService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }

        public async Task<AppResponse<string>> AddUpdateMedicalHistory(MedicalHistoryDto request)
        {
            var entity = await _repository.FirstOrDefaultAsync(x => x.ClientId == request.ClientId);// && ((request.ProgressNoteId == null || request.ProgressNoteId == 0) ? x.ProgressNoteId == null : x.ProgressNoteId == request.ProgressNoteId)).FirstOrDefaultAsync();

            if (entity != null)
            {
                entity.MedicalCondition = request.MedicalCondition;
                entity.PastSurgeries = request.PastSurgeries;
                entity.CurrentMedication = request.CurrentMedication;
                entity.MediciationAllergies = request.MediciationAllergies;
                entity.PrimaryCareProvider = request.PrimaryCareProvider;
                entity.IsContactThem = request.IsContactThem;
                entity.PCPPhoneNumber = request.PCPPhoneNumber;
                entity.Pregnant = request.Pregnant;
                entity.Breastfeeding = request.Breastfeeding;
                entity.OTCsSupplemets = request.OTCsSupplemets;
                entity.OtherTreatingSpecialities = request.OtherTreatingSpecialities;
                entity.ResolvedDiagnosis = request.ResolvedDiagnosis;
                entity.NarrativeSummary = request.NarrativeSummary;
                entity.IsActive = request.IsActive;
                entity.IsDeleted = request.IsDeleted;

                //var response = await CreateSummary(entity);
                //if (response != null)
                //{
                //    entity.NarrativeSummary = response.Content;

                //}

                await _repository.UpdateAsync(entity);
                return AppResponse.Success("", CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }

            else
            {
                MedicalHistory entityToAdd = new MedicalHistory()
                {
                    ClientId = request.ClientId,
                    ProgressNoteId = request.ProgressNoteId == 0 || request.ProgressNoteId == null ? null : request.ProgressNoteId,
                    MedicalCondition = request.MedicalCondition,
                    PastSurgeries = request.PastSurgeries,
                    CurrentMedication = request.CurrentMedication,
                    MediciationAllergies = request.MediciationAllergies,
                    PrimaryCareProvider = request.PrimaryCareProvider,
                    IsContactThem = request.IsContactThem,
                    PCPPhoneNumber = request.PCPPhoneNumber,
                    Pregnant = request.Pregnant,
                    Breastfeeding = request.Breastfeeding,
                    OTCsSupplemets = request.OTCsSupplemets,
                    ResolvedDiagnosis = request.ResolvedDiagnosis,
                    OtherTreatingSpecialities = request.OtherTreatingSpecialities,
                    NarrativeSummary = request.NarrativeSummary,
                    IsActive = request.IsActive,
                    IsDeleted = request.IsDeleted,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress
                };

                //var response = await CreateSummary(entityToAdd);
                //if (response != null)
                //{
                //    entityToAdd.NarrativeSummary = response.Content;

                //}

                await _repository.AddAsync(entityToAdd);
                return AppResponse.Success("", CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<MedicalHistoryDto>> GetMedicalHistoryById(int ClientId)
        {
            var medicalHistory = await _repository.FirstOrDefaultAsync(x => x.ClientId == ClientId);

            if (medicalHistory == null || !medicalHistory.IsActive || medicalHistory.IsDeleted)
            {
                return AppResponse.Fail<MedicalHistoryDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var medicalHistoryDto = medicalHistory.Adapt<MedicalHistoryDto>();

            return AppResponse.Success(medicalHistoryDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        /*private async Task<Core.Features.ProgressNote.OpenAiModel.MessageDto> CreateSummary(MedicalHistory data)
        {
            var summaryData = System.IO.File.ReadAllText(_env.WebRootPath + "/Template/MedicalHistory.txt");
            summaryData = summaryData.Replace("{{MedicalCondition}}", data.MedicalCondition != "" ? data.MedicalCondition + "," : "None ,");
            summaryData = summaryData.Replace("{{PastSurgeries}}", data.PastSurgeries != "" ? data.PastSurgeries + "," : "None ,");
            summaryData = summaryData.Replace("{{CurrentMedications}}", data.CurrentMedication != "" ? data.CurrentMedication + "," : "None ,");
            summaryData = summaryData.Replace("{{MedicationAllergies}}", data.MediciationAllergies != "" ? data.MediciationAllergies + "," : "None ,");
            summaryData = summaryData.Replace("{{PrimaryCareProvider}}", data.PrimaryCareProvider != "" ? data.PrimaryCareProvider + "," : "None ,");
            summaryData = summaryData.Replace("{{PhoneNumber}}", data.PCPPhoneNumber != "" ? data.PCPPhoneNumber + "," : "None ,");
            if (data.Breastfeeding == 1)
            {
                summaryData = summaryData.Replace("{{Breastfeeding}}", "is Brestfeeding ,");
            }
            if (data.Breastfeeding == 2)
            {
                summaryData = summaryData.Replace("{{Breastfeeding}}", "is not Brestfeeding ,");
            }
            if (data.Pregnant == 1)
            {
                summaryData = summaryData.Replace("{{Pregnant}}", "is pregnant ,");
            }
            if (data.Pregnant == 2)
            {
                summaryData = summaryData.Replace("{{Pregnant}}", "is not pregnant ,");
            }
            summaryData = summaryData.Replace("{{ResolvedDiagnosis}}", data.ResolvedDiagnosis != "" ? data.ResolvedDiagnosis + "," : "None ,");
            summaryData = summaryData.Replace("{{OTCsSupplemets}}", data.OTCsSupplemets != "" ? data.OTCsSupplemets + "," : "None ,");
            summaryData = summaryData.Replace("{{OtherTreatingSpecialities}}", data.OtherTreatingSpecialities != "" ? data.OtherTreatingSpecialities + "," : "None  ,");
            summaryData = summaryData.Replace("\n", " ");
            string json = $@"
             {{
                ""model"": ""gpt-3.5-turbo"",
                ""messages"": [
                    {{
                         ""role"": ""system"",
                         ""content"": ""You are a helpful assistant.""
                     }},
                      {{
                          ""role"": ""user"",
                         ""content"": ""{summaryData}""
                     }}
                              ]
             }}";
            //FROM 
            var response = await _openAI.OpenAi(json);
            return response;
        }
    }*/
    }
}
