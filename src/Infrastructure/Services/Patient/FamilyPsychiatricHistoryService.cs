using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.FamilyPsychiatricHistory;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class FamilyPsychiatricHistoryService : IFamilyPsychiatricHistoryService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<FamilyPsychiatricHistory> _repository;
        private readonly ILogger<FamilyPsychiatricHistoryService> _logger;

        public FamilyPsychiatricHistoryService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<FamilyPsychiatricHistory> repository, ILogger<FamilyPsychiatricHistoryService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AddUpdateFamilyPsychiatricHistory(FamilyPsychiatricHistoryDto request)
        {
            var entity = await _repository.FirstOrDefaultAsync(x => x.ClientId == request.ClientId);// && (request.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == request.ProgressNoteId)).FirstOrDefaultAsync();

            if (entity != null)
            {
                entity.CheckMentalHealthConcerns = request.CheckMentalHealthConcerns;
                entity.DepressionFamilyMember = request.DepressionFamilyMember;
                entity.DepressionComments = request.DepressionComments;
                entity.BipolarFamilyMember = request.BipolarFamilyMember;
                entity.BipolarComments = request.BipolarComments;
                entity.PosttraumaticFamilyMember = request.PosttraumaticFamilyMember;
                entity.PosttraumaticComments = request.PosttraumaticComments;
                entity.PanicAttacksFamilyMember = request.PanicAttacksFamilyMember;
                entity.PanicAttacksComments = request.PanicAttacksComments;
                entity.SchizophreniaFamilyMember = request.SchizophreniaFamilyMember;
                entity.SchizophreniaComments = request.SchizophreniaComments;
                entity.SubstanceAbuseFamilyMember = request.SubstanceAbuseFamilyMember;
                entity.SubstanceAbuseComments = request.SubstanceAbuseComments;
                entity.EatingDisorderFamilyMember = request.EatingDisorderFamilyMember;
                entity.EatingDisorderComments = request.EatingDisorderComments;
                entity.AutismFamilyMember = request.AutismFamilyMember;
                entity.AutismComments = request.AutismComments;
                entity.SuicideFamilyMember = request.SuicideFamilyMember;
                entity.SuicideComments = request.SuicideComments;
                entity.OtherFamilyMember = request.OtherFamilyMember;
                entity.OtherComments = request.OtherComments;
                entity.LastModifiedOn = DateTime.Now;
                entity.ImmediateBiologicalRelatives = request.ImmediateBiologicalRelatives;
                entity.ExtendedBiologicalRelatives = request.ExtendedBiologicalRelatives;
                entity.NarrativeSummary = request.NarrativeSummary;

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
                FamilyPsychiatricHistory entityToAdd = new FamilyPsychiatricHistory()
                {
                    ClientId = request.ClientId,
                    ProgressNoteId = request.ProgressNoteId == 0 ? null : request.ProgressNoteId,
                    CheckMentalHealthConcerns = request.CheckMentalHealthConcerns,
                    DepressionFamilyMember = request.DepressionFamilyMember,
                    DepressionComments = request.DepressionComments,
                    BipolarFamilyMember = request.BipolarFamilyMember,
                    BipolarComments = request.BipolarComments,
                    PosttraumaticFamilyMember = request.PosttraumaticFamilyMember,
                    PosttraumaticComments = request.PosttraumaticComments,
                    PanicAttacksFamilyMember = request.PanicAttacksFamilyMember,
                    PanicAttacksComments = request.PanicAttacksComments,
                    SchizophreniaFamilyMember = request.SchizophreniaFamilyMember,
                    SchizophreniaComments = request.SchizophreniaComments,
                    SubstanceAbuseFamilyMember = request.SubstanceAbuseFamilyMember,
                    SubstanceAbuseComments = request.SubstanceAbuseComments,
                    EatingDisorderFamilyMember = request.EatingDisorderFamilyMember,
                    EatingDisorderComments = request.EatingDisorderComments,
                    AutismFamilyMember = request.AutismFamilyMember,
                    AutismComments = request.AutismComments,
                    SuicideFamilyMember = request.SuicideFamilyMember,
                    SuicideComments = request.SuicideComments,
                    OtherFamilyMember = request.OtherFamilyMember,
                    OtherComments = request.OtherComments,
                    ImmediateBiologicalRelatives = request.ImmediateBiologicalRelatives,
                    ExtendedBiologicalRelatives = request.ExtendedBiologicalRelatives,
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

        public async Task<AppResponse<FamilyPsychiatricHistoryDto>> GetFamilyPsychiatricHistoryById(int ClientId)
        {
            var familyPsychiatricHistory = await _repository.FirstOrDefaultAsync(x => x.ClientId == ClientId);

            if (familyPsychiatricHistory == null || !familyPsychiatricHistory.IsActive || familyPsychiatricHistory.IsDeleted)
            {
                return AppResponse.Fail<FamilyPsychiatricHistoryDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var familyPsychiatricHistoryDto = familyPsychiatricHistory.Adapt<FamilyPsychiatricHistoryDto>();

            return AppResponse.Success(familyPsychiatricHistoryDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        //private async Task<MessageDto> CreateSummary(FamilyPsychiatricHistory data)
        //{
        //    var summaryData = System.IO.File.ReadAllText(_env.WebRootPath + "/Template/FamilyPsychiatricHistory.txt");
        //    summaryData = summaryData.Replace("{{DepressionFM}}", data.DepressionFamilyMember != "" ? data.DepressionFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{DepressionCS}}", data.DepressionComments != "" ? data.DepressionComments : "None");
        //    summaryData = summaryData.Replace("{{BipolarDisorderFM}}", data.BipolarFamilyMember != "" ? data.BipolarFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{BipolarDisorderCS}}", data.BipolarComments != "" ? data.BipolarComments : "None");
        //    summaryData = summaryData.Replace("{{PosttraumaticFM}}", data.PosttraumaticFamilyMember != "" ? data.PosttraumaticFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{PosttraumaticCS}}", data.PosttraumaticComments != "" ? data.PosttraumaticComments : "None");
        //    summaryData = summaryData.Replace("{{PanicAttacksFM}}", data.PanicAttacksFamilyMember != "" ? data.PanicAttacksFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{PanicAttacksCS}}", data.PanicAttacksComments != "" ? data.PanicAttacksComments : "None");
        //    summaryData = summaryData.Replace("{{SchizophreniaFM}}", data.SchizophreniaFamilyMember != "" ? data.SchizophreniaFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{SchizophreniaCS}}", data.SchizophreniaComments != "" ? data.SchizophreniaComments : "None");
        //    summaryData = summaryData.Replace("{{SubstanceAbuseFM}}", data.SubstanceAbuseFamilyMember != "" ? data.SubstanceAbuseFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{SubstanceAbuseCS}}", data.SubstanceAbuseComments != "" ? data.SubstanceAbuseComments : "None");
        //    summaryData = summaryData.Replace("{{EatingDisordersFM}}", data.EatingDisorderFamilyMember != "" ? data.EatingDisorderFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{EatingDisordersCS}}", data.EatingDisorderComments != "" ? data.EatingDisorderComments : "None");
        //    summaryData = summaryData.Replace("{{AutismFM}}", data.AutismFamilyMember != "" ? data.AutismFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{AutismCS}}", data.AutismComments != "" ? data.AutismComments : "None");
        //    summaryData = summaryData.Replace("{{SuicideAttemptFM}}", data.SuicideFamilyMember != "" ? data.SuicideFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{SuicideAttemptCS}}", data.SuicideComments != "" ? data.SuicideComments : "None");
        //    summaryData = summaryData.Replace("{{OtherFM}}", data.OtherFamilyMember != "" ? data.OtherFamilyMember : "None");
        //    summaryData = summaryData.Replace("{{OtherCS}}", data.OtherComments != "" ? data.OtherComments : "None");

        //    summaryData = summaryData.Replace("{{ImmediateBiologicalRelatives}}", data.ImmediateBiologicalRelatives);

        //    summaryData = summaryData.Replace("{{ExtendedBiologicalRelatives}}", data.ExtendedBiologicalRelatives);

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
