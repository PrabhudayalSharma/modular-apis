using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.SubtanceAbuseHistory;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class SubstanceAbuseHistoryService : ISubstanceAbuseHistoryService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<SubstanceAbuseHistoryService> _logger;

        public SubstanceAbuseHistoryService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             ILogger<SubstanceAbuseHistoryService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AddUpdateSubtanceAbuseHistory(SubtanceAbuseHistoryResponseDto addUpdateSubtanceAbuseHistoryDto)
        {
            //Update Substance Abuse History
            var substanceAbuse = await _dbContext.Set<SubstanceAbuseHistory>().FirstOrDefaultAsync(x => x.ClientId == addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.ClientId);// && (addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.ProgressNoteId));
            if (substanceAbuse != null)
            {
                substanceAbuse.AlcoholYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.AlcoholYearUsed;
                substanceAbuse.AlcoholHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.AlcoholHighestUsed;
                substanceAbuse.AlcoholCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.AlcoholCurrentUsed;
                substanceAbuse.TobaccoYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.TobaccoYearUsed;
                substanceAbuse.TobaccoHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.TobaccoHighestUsed;
                substanceAbuse.TobaccoCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.TobaccoCurrentUsed;
                substanceAbuse.OpioidsYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.OpioidsYearUsed;
                substanceAbuse.OpioidsHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.OpioidsHighestUsed;
                substanceAbuse.OpioidsCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.OpioidsCurrentUsed;
                substanceAbuse.BenzodiazepinesYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.BenzodiazepinesYearUsed;
                substanceAbuse.BenzodiazepinesHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.BenzodiazepinesHighestUsed;
                substanceAbuse.BenzodiazepinesCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.BenzodiazepinesCurrentUsed;
                substanceAbuse.CocaineYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.CocaineYearUsed;
                substanceAbuse.CocaineHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.CocaineHighestUsed;
                substanceAbuse.CocaineCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.CocaineCurrentUsed;
                substanceAbuse.MethamphetamineYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MethamphetamineYearUsed;
                substanceAbuse.MethamphetamineHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MethamphetamineHighestUsed;
                substanceAbuse.MethamphetamineCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MethamphetamineCurrentUsed;
                substanceAbuse.MarijuanaYearUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MarijuanaYearUsed;
                substanceAbuse.MarijuanaHighestUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MarijuanaHighestUsed;
                substanceAbuse.MarijuanaCurrentUsed = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.MarijuanaCurrentUsed;
                substanceAbuse.NoSubstanceAbuseConcerns = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.NoSubstanceAbuseConcerns;
                substanceAbuse.BlackoutsHx = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.BlackoutsHx;
                substanceAbuse.InfectiousDiseaseHx = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.InfectiousDiseaseHx;
                substanceAbuse.SubstanceHx = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.SubstanceHx;
                substanceAbuse.NarrativeSummary = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.NarrativeSummary;

                //var response = await CreateSummarySubstanceAbuse(addUpdateSubtanceAbuseHistoryDto);
                //if (response != null)
                //{
                //    res.NarrativeSummary = response.Content;

                //}

                _dbContext.Set<SubstanceAbuseHistory>().Update(substanceAbuse);
                await _dbContext.SaveChangesAsync();

                // update Other Substances Abuse History
                {
                    var otherSubstancesHistory = await _dbContext.Set<OtherSubstancesAbuseHistory>().FirstOrDefaultAsync(x => x.SubstanceAbuseHistoryId == addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.SubstanceAbuseHistoryId);
                    if (otherSubstancesHistory != null)
                    {
                        otherSubstancesHistory.YearUsed = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.YearUsed;
                        otherSubstancesHistory.HighestUsed = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.HighestUsed;
                        otherSubstancesHistory.CurrentUsed = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.CurrentUsed;
                        otherSubstancesHistory.HistoryOfDetox = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.HistoryOfDetox;
                        otherSubstancesHistory.LegalConsequences = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.LegalConsequences;
                        _dbContext.Set<OtherSubstancesAbuseHistory>().Update(otherSubstancesHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.SubstanceAbuseHistoryId = substanceAbuse.SubstanceAbuseHistoryId;
                        OtherSubstancesAbuseHistory otherSubstancesAbuseHistory = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.Adapt<OtherSubstancesAbuseHistory>();
                        otherSubstancesAbuseHistory.OtherSubstancesAbuseHistoryId = 0;

                        await _dbContext.Set<OtherSubstancesAbuseHistory>().AddAsync(otherSubstancesAbuseHistory);
                    }
                }
                return AppResponse.Success("Success", CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                SubstanceAbuseHistory substanceAbuseHistory = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.Adapt<SubstanceAbuseHistory>();
                substanceAbuseHistory.ProgressNoteId = addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.ProgressNoteId == 0 ? null : addUpdateSubtanceAbuseHistoryDto.subtanceAbuseHistoryDto.ProgressNoteId;
                substanceAbuseHistory.SubstanceAbuseHistoryId = 0;

                //var response = await CreateSummarySubstanceAbuse(addUpdateSubtanceAbuseHistoryDto);
                //if (response != null)
                //{
                //    substanceAbuseHistory.NarrativeSummary = response.Content;

                //}

                await _dbContext.Set<SubstanceAbuseHistory>().AddAsync(substanceAbuseHistory);
                var res2 = await _dbContext.SaveChangesAsync();
                if (res2 > 0)
                {
                    // Add Other Substances Abuse History
                    if (addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.SubstanceAbuseHistoryId == 0)
                    {
                        addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.SubstanceAbuseHistoryId = substanceAbuseHistory.SubstanceAbuseHistoryId;
                        OtherSubstancesAbuseHistory otherSubstancesAbuseHistory = addUpdateSubtanceAbuseHistoryDto.otherSubtanceAbuseHistoryDto.Adapt<OtherSubstancesAbuseHistory>();
                        otherSubstancesAbuseHistory.OtherSubstancesAbuseHistoryId = 0;

                        await _dbContext.Set<OtherSubstancesAbuseHistory>().AddAsync(otherSubstancesAbuseHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                }
                return AppResponse.Success("Success", CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<SubtanceAbuseHistoryResponseDto>> GetSubtanceAbuseHistoryById(int ClientId)
        {
            SubtanceAbuseHistoryResponseDto response = new SubtanceAbuseHistoryResponseDto();
            var res = await _dbContext.Set<SubstanceAbuseHistory>().FirstOrDefaultAsync(x => x.ClientId == ClientId);// && x.ProgressNoteId == null && x.IsDeleted == false);
            if (res != null)
            {
                response.subtanceAbuseHistoryDto = res.Adapt<SubtanceAbuseHistoryDto>();
                var dbOtherHistory = await _dbContext.Set<OtherSubstancesAbuseHistory>().FirstOrDefaultAsync(x => x.SubstanceAbuseHistoryId == res.SubstanceAbuseHistoryId);
                if (dbOtherHistory != null)
                {
                    response.otherSubtanceAbuseHistoryDto = dbOtherHistory.Adapt<OtherSubtanceAbuseHistoryDto>();
                }
            }
            return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        /*private async Task<MessageDto> CreateSummarySubstanceAbuse(SubtanceAbuseHistoryResponseDto data)
        {
            var summaryData = System.IO.File.ReadAllText(_env.WebRootPath + "/Template/SubstanceAbuseHistory.txt");
            summaryData = summaryData.Replace("{{OtherYears}}", !string.IsNullOrEmpty(data.otherSubtanceAbuseHistoryDto.YearUsed) ? data.otherSubtanceAbuseHistoryDto.YearUsed : "None");
            summaryData = summaryData.Replace("{{OtherHighest}}", !string.IsNullOrEmpty(data.otherSubtanceAbuseHistoryDto.HighestUsed) ? data.otherSubtanceAbuseHistoryDto.HighestUsed : "None");
            summaryData = summaryData.Replace("{{OtherCurrent}}", !string.IsNullOrEmpty(data.otherSubtanceAbuseHistoryDto.CurrentUsed) ? data.otherSubtanceAbuseHistoryDto.CurrentUsed : "None");
            summaryData = summaryData.Replace("{{Rehab}}", !string.IsNullOrEmpty(data.otherSubtanceAbuseHistoryDto.HistoryOfDetox) ? data.otherSubtanceAbuseHistoryDto.HistoryOfDetox : "None");
            summaryData = summaryData.Replace("{{SocialLegal}}", !string.IsNullOrEmpty(data.otherSubtanceAbuseHistoryDto.LegalConsequences) ? data.otherSubtanceAbuseHistoryDto.LegalConsequences : "None");

            summaryData = summaryData.Replace("{{MarijuanaCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MarijuanaCurrentUsed) ? data.subtanceAbuseHistoryDto.MarijuanaCurrentUsed : "None");
            summaryData = summaryData.Replace("{{MarijuanaYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MarijuanaYearUsed) ? data.subtanceAbuseHistoryDto.MarijuanaYearUsed : "None");
            summaryData = summaryData.Replace("{{MarijuanaHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MarijuanaHighestUsed) ? data.subtanceAbuseHistoryDto.MarijuanaHighestUsed : "None");

            summaryData = summaryData.Replace("{{MethamphetamineCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MethamphetamineCurrentUsed) ? data.subtanceAbuseHistoryDto.MethamphetamineCurrentUsed : "None");
            summaryData = summaryData.Replace("{{MethamphetamineHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MethamphetamineHighestUsed) ? data.subtanceAbuseHistoryDto.MethamphetamineHighestUsed : "None");
            summaryData = summaryData.Replace("{{MethamphetamineYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.MethamphetamineYearUsed) ? data.subtanceAbuseHistoryDto.MethamphetamineYearUsed : "None");

            summaryData = summaryData.Replace("{{CocaineCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.CocaineCurrentUsed) ? data.subtanceAbuseHistoryDto.CocaineCurrentUsed : "None");
            summaryData = summaryData.Replace("{{CocaineHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.CocaineHighestUsed) ? data.subtanceAbuseHistoryDto.CocaineHighestUsed : "None");
            summaryData = summaryData.Replace("{{CocaineYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.CocaineYearUsed) ? data.subtanceAbuseHistoryDto.CocaineYearUsed : "None");

            summaryData = summaryData.Replace("{{BenzodiazepinesCurrentUsed}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.BenzodiazepinesCurrentUsed) ? data.subtanceAbuseHistoryDto.BenzodiazepinesCurrentUsed : "None");
            summaryData = summaryData.Replace("{{BenzodiazepinesHighestUsed}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.BenzodiazepinesHighestUsed) ? data.subtanceAbuseHistoryDto.BenzodiazepinesHighestUsed : "None");
            summaryData = summaryData.Replace("{{BenzodiazepinesYearUsed}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.BenzodiazepinesYearUsed) ? data.subtanceAbuseHistoryDto.BenzodiazepinesYearUsed : "None");

            summaryData = summaryData.Replace("{{OpioidsCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.OpioidsCurrentUsed) ? data.subtanceAbuseHistoryDto.OpioidsCurrentUsed : "None");
            summaryData = summaryData.Replace("{{OpioidsHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.OpioidsHighestUsed) ? data.subtanceAbuseHistoryDto.OpioidsHighestUsed : "None");
            summaryData = summaryData.Replace("{{OpioidsYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.OpioidsYearUsed) ? data.subtanceAbuseHistoryDto.OpioidsYearUsed : "None");

            summaryData = summaryData.Replace("{{TobaccoCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.TobaccoCurrentUsed) ? data.subtanceAbuseHistoryDto.TobaccoCurrentUsed : "None");
            summaryData = summaryData.Replace("{{TobaccoHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.TobaccoHighestUsed) ? data.subtanceAbuseHistoryDto.TobaccoHighestUsed : "None");
            summaryData = summaryData.Replace("{{TobaccoYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.TobaccoYearUsed) ? data.subtanceAbuseHistoryDto.TobaccoYearUsed : "None");

            summaryData = summaryData.Replace("{{AlcoholCurrent}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.AlcoholCurrentUsed) ? data.subtanceAbuseHistoryDto.AlcoholCurrentUsed : "None");
            summaryData = summaryData.Replace("{{AlcoholHighest}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.AlcoholHighestUsed) ? data.subtanceAbuseHistoryDto.AlcoholHighestUsed : "None");
            summaryData = summaryData.Replace("{{AlcoholYears}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.AlcoholYearUsed) ? data.subtanceAbuseHistoryDto.AlcoholYearUsed : "None");

            summaryData = summaryData.Replace("{{BlackoutsHx}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.BlackoutsHx) ? data.subtanceAbuseHistoryDto.BlackoutsHx : "None");

            summaryData = summaryData.Replace("{{SubstanceHx}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.SubstanceHx) ? data.subtanceAbuseHistoryDto.SubstanceHx : "None");

            summaryData = summaryData.Replace("{{InfectiousDiseaseHx}}", !string.IsNullOrEmpty(data.subtanceAbuseHistoryDto.InfectiousDiseaseHx) ? data.subtanceAbuseHistoryDto.InfectiousDiseaseHx : "None");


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

            var response = await _openAI.OpenAi(json);
            return response;
        }*/
    }
}
