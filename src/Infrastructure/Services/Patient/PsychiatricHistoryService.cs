using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.PsychiatricHistory;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class PsychiatricHistoryService : IPsychiatricHistoryService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<PsychiatricHistory> _repository;
        private readonly ILogger<PsychiatricHistoryService> _logger;

        public PsychiatricHistoryService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<PsychiatricHistory> repository, ILogger<PsychiatricHistoryService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AddUpdatePsychiatricHistory(AddUpdatePsychiatricHistoryDto request)
        {
            var entity = await _repository.FirstOrDefaultAsync(x => x.ClientId == request.ClientId); //&& (request.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == request.ProgressNoteId)

            if (entity != null)
            {
                entity.ReasonForAppointment = request.ReasonForAppointment;
                entity.PreviousPsychiatricProvider = request.PreviousPsychiatricProvider;
                entity.NameCurrentTherapist = request.NameCurrentTherapist;
                entity.IsPreviousPsychiatric = request.IsPreviousPsychiatric;
                entity.DatesOfPreviousPsychiatric = request.DatesOfPreviousPsychiatric;
                entity.ReasonAttemptSuicide = request.ReasonAttemptSuicide;
                entity.IsAttemptSuicide = request.IsAttemptSuicide;
                entity.EatingDisorder = request.EatingDisorder;
                entity.IsSelfMutilation = request.IsSelfMutilation;
                entity.IssuesCuttingSelfMutilation = request.IssuesCuttingSelfMutilation;
                entity.LastModifiedOn = DateTime.Now;
                entity.PsychiatricInpatientTreatment = request.PsychiatricInpatientTreatment;
                entity.SubAbuseInpatientTreatment = request.SubAbuseInpatientTreatment;
                entity.PreviousOutputTreatment = request.PreviousOutputTreatment;
                entity.CurrentPsychotropicUse = request.CurrentPsychotropicUse;
                entity.PreviousPsychotropicUse = request.PreviousPsychotropicUse;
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
                PsychiatricHistory entityToAdd = new PsychiatricHistory()
                {
                    ClientId = request.ClientId,
                    ProgressNoteId = request.ProgressNoteId == 0 ? null : request.ProgressNoteId,
                    ReasonForAppointment = request.ReasonForAppointment,
                    PreviousPsychiatricProvider = request.PreviousPsychiatricProvider,
                    NameCurrentTherapist = request.NameCurrentTherapist,
                    IsPreviousPsychiatric = request.IsPreviousPsychiatric,
                    DatesOfPreviousPsychiatric = request.DatesOfPreviousPsychiatric,
                    ReasonAttemptSuicide = request.ReasonAttemptSuicide,
                    IsAttemptSuicide = request.IsAttemptSuicide,
                    EatingDisorder = request.EatingDisorder,
                    IsSelfMutilation = request.IsSelfMutilation,
                    IssuesCuttingSelfMutilation = request.IssuesCuttingSelfMutilation,
                    PsychiatricInpatientTreatment = request.PsychiatricInpatientTreatment,
                    SubAbuseInpatientTreatment = request.SubAbuseInpatientTreatment,
                    PreviousOutputTreatment = request.PreviousOutputTreatment,
                    CurrentPsychotropicUse = request.CurrentPsychotropicUse,
                    PreviousPsychotropicUse = request.PreviousPsychotropicUse,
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

        public async Task<AppResponse<PsychiatricHistoryResponseDto>> GetPsychiatricHistoryById(int ClientId)
        {
            var psychiatricHistory = await _repository.FirstOrDefaultAsync(x => x.ClientId == ClientId);

            if (psychiatricHistory == null || !psychiatricHistory.IsActive || psychiatricHistory.IsDeleted)
            {
                return AppResponse.Fail<PsychiatricHistoryResponseDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var psychiatricHistoryDto = psychiatricHistory.Adapt<PsychiatricHistoryResponseDto>();

            return AppResponse.Success(psychiatricHistoryDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }


        //private async Task<MessageDto> CreateSummary(PsychiatricHistory data)
        //{

        //    var summaryData = System.IO.File.ReadAllText(_env.WebRootPath + "/Template/PsychiatricHistory.txt");
        //    summaryData = summaryData.Replace("{{AppointmentReason}}", !string.IsNullOrEmpty(data.ReasonForAppointment) ? data.ReasonForAppointment : "None");
        //    summaryData = summaryData.Replace("{{PreviousPsychiatricProvider}}", !string.IsNullOrEmpty(data.PreviousPsychiatricProvider) ? data.PreviousPsychiatricProvider : "None");
        //    summaryData = summaryData.Replace("{{CurrentTherapist}}", !string.IsNullOrEmpty(data.NameCurrentTherapist) ? data.NameCurrentTherapist : "None");
        //    summaryData = summaryData.Replace("{{PsychiatricHospitalizations}}", !string.IsNullOrEmpty(data.DatesOfPreviousPsychiatric) ? data.DatesOfPreviousPsychiatric : "None");
        //    summaryData = summaryData.Replace("{{suicideAttempt}}", !string.IsNullOrEmpty(data.ReasonAttemptSuicide) ? data.ReasonAttemptSuicide : "None");
        //    summaryData = summaryData.Replace("{{EatingDisorder}}", !string.IsNullOrEmpty(data.EatingDisorder) ? data.EatingDisorder : "None");
        //    summaryData = summaryData.Replace("{{SelfMutation}}", !string.IsNullOrEmpty(data.IssuesCuttingSelfMutilation) ? data.IssuesCuttingSelfMutilation : "None");

        //    summaryData = summaryData.Replace("{{PreviousPsychotropicUse}}", !string.IsNullOrEmpty(data.PreviousPsychotropicUse) ? data.PreviousPsychotropicUse : "None");
        //    summaryData = summaryData.Replace("{{CurrentPsychotropicUse}}", !string.IsNullOrEmpty(data.CurrentPsychotropicUse) ? data.CurrentPsychotropicUse : "None");
        //    summaryData = summaryData.Replace("{{PsychiatricInpatientTreatment}}", !string.IsNullOrEmpty(data.PsychiatricInpatientTreatment) ? data.PsychiatricInpatientTreatment : "None");
        //    summaryData = summaryData.Replace("{{SubAbuseInpatientTreatment}}", !string.IsNullOrEmpty(data.SubAbuseInpatientTreatment) ? data.SubAbuseInpatientTreatment : "None");
        //    summaryData = summaryData.Replace("{{PreviousOutputTreatment}}", !string.IsNullOrEmpty(data.PreviousOutputTreatment) ? data.PreviousOutputTreatment : "None");

        //    summaryData = summaryData.Replace("\n", " ");
        //    string json = $@"
        //     {{
        //        ""model"": ""gpt-3.5-turbo"",
        //        ""messages"": [
        //            {{
        //                 ""role"": ""system"",
        //                 ""content"": ""You are a helpful assistant.""
        //             }},
        //              {{
        //                  ""role"": ""user"",
        //                 ""content"": ""{summaryData}""
        //             }}
        //                      ]
        //     }}";

        //    var response = await _openAI.OpenAi(json);
        //    return response;
        //}
    }
}
