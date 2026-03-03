using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.SocialHistory;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class SocialHistoryService : ISocialHistoryService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<SocialHistoryService> _logger;

        public SocialHistoryService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             ILogger<SocialHistoryService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;

        }
        public async Task<AppResponse<string>> AddUpdateSocialHistory(SocialHistoryDto addSocialHistoryRequestDto)
        {
            if (addSocialHistoryRequestDto != null)
            {
                if (addSocialHistoryRequestDto.otherSocialHistoryDto != null)
                {
                    var dbRes = await _dbContext.Set<OtherSocialHistory>().FirstOrDefaultAsync(x => x.ClientId == addSocialHistoryRequestDto.otherSocialHistoryDto.ClientId);// && (addSocialHistoryRequestDto.otherSocialHistoryDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addSocialHistoryRequestDto.otherSocialHistoryDto.ProgressNoteId));
                    if (dbRes != null)
                    {
                        dbRes.ReligiousPrefrence = addSocialHistoryRequestDto.otherSocialHistoryDto.ReligiousPrefrence;
                        dbRes.LegalProblems = addSocialHistoryRequestDto.otherSocialHistoryDto.LegalProblems;
                        dbRes.SignificantChange = addSocialHistoryRequestDto.otherSocialHistoryDto.SignificantChange;
                        dbRes.OtherPatientInformaion = addSocialHistoryRequestDto.otherSocialHistoryDto.OtherPatientInformaion;
                        dbRes.AccessToFirearms = addSocialHistoryRequestDto.otherSocialHistoryDto.AccessToFirearms;
                        dbRes.Hobbies = addSocialHistoryRequestDto.otherSocialHistoryDto.Hobbies;
                        dbRes.NarrativeSummary = addSocialHistoryRequestDto.otherSocialHistoryDto.NarrativeSummary;


                        //var response = await CreateSummaryOtherSocialHistory(addSocialHistoryRequestDto);

                        //if (response != null)
                        //{
                        //    dbRes.NarrativeSummary = response.Content;

                        //}
                        _dbContext.Set<OtherSocialHistory>().Update(dbRes);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        OtherSocialHistory OtherSocialHistory = addSocialHistoryRequestDto.otherSocialHistoryDto.
                           Adapt<OtherSocialHistory>();
                        OtherSocialHistory.CreatedOn = DateTime.Now;
                        OtherSocialHistory.ProgressNoteId = addSocialHistoryRequestDto.otherSocialHistoryDto.ProgressNoteId == 0 ? null : addSocialHistoryRequestDto.otherSocialHistoryDto.ProgressNoteId;


                        //var response = await CreateSummaryOtherSocialHistory(addSocialHistoryRequestDto);
                        //if (response != null)
                        //{
                        //    OtherSocialHistory.NarrativeSummary = response.Content;
                        //}

                        OtherSocialHistory.OtherSocialHistoryId = 0;
                        await _dbContext.Set<OtherSocialHistory>().AddAsync(OtherSocialHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                }

                //AddUpdate RelationShipHistory
                if (addSocialHistoryRequestDto.relationShipHistoryDto != null)
                {

                    var dbRes = await _dbContext.Set<RelationShipHistory>().FirstOrDefaultAsync(x => x.ClientId == addSocialHistoryRequestDto.relationShipHistoryDto.ClientId);// && (addSocialHistoryRequestDto.relationShipHistoryDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addSocialHistoryRequestDto.relationShipHistoryDto.ProgressNoteId));
                    if (dbRes != null)
                    {
                        dbRes.MaterialStatus = addSocialHistoryRequestDto.relationShipHistoryDto.MaterialStatus;
                        dbRes.NumberOfChildren = addSocialHistoryRequestDto.relationShipHistoryDto.NumberOfChildren;
                        dbRes.CurrentLiving = addSocialHistoryRequestDto.relationShipHistoryDto.CurrentLiving;

                        _dbContext.Set<RelationShipHistory>().Update(dbRes);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        RelationShipHistory relationShipHistory = addSocialHistoryRequestDto.relationShipHistoryDto.Adapt<RelationShipHistory>();
                        relationShipHistory.CreatedOn = DateTime.Now;
                        relationShipHistory.ProgressNoteId = addSocialHistoryRequestDto.relationShipHistoryDto.ProgressNoteId == 0 ? null : addSocialHistoryRequestDto.relationShipHistoryDto.ProgressNoteId;
                        relationShipHistory.RelationShipHistoryId = 0;

                        await _dbContext.Set<RelationShipHistory>().AddAsync(relationShipHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                }

                //AddUpdate EducationalWorkHistory
                if (addSocialHistoryRequestDto.educationalWorkHistoryDto != null)
                {

                    var dbRes = await _dbContext.Set<EducationalWorkHistory>().FirstOrDefaultAsync(x => x.ClientId == addSocialHistoryRequestDto.educationalWorkHistoryDto.ClientId);// && (addSocialHistoryRequestDto.educationalWorkHistoryDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addSocialHistoryRequestDto.educationalWorkHistoryDto.ProgressNoteId));
                    if (dbRes != null)
                    {
                        dbRes.HighestEducation = addSocialHistoryRequestDto.educationalWorkHistoryDto.HighestEducation;
                        dbRes.CurrentEmployment = addSocialHistoryRequestDto.educationalWorkHistoryDto.CurrentEmployment;
                        dbRes.PreviousEmployment = addSocialHistoryRequestDto.educationalWorkHistoryDto.PreviousEmployment;
                        dbRes.MilitaryExperience = addSocialHistoryRequestDto.educationalWorkHistoryDto.MilitaryExperience;
                        dbRes.AcademicPerformance = addSocialHistoryRequestDto.educationalWorkHistoryDto.AcademicPerformance;
                        dbRes.SchoolSocialExperience = addSocialHistoryRequestDto.educationalWorkHistoryDto.SchoolSocialExperience;

                        _dbContext.Set<EducationalWorkHistory>().Update(dbRes);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        EducationalWorkHistory educationalWorkHistory = addSocialHistoryRequestDto.educationalWorkHistoryDto.Adapt<EducationalWorkHistory>();
                        educationalWorkHistory.CreatedOn = DateTime.Now;
                        educationalWorkHistory.ProgressNoteId = addSocialHistoryRequestDto.educationalWorkHistoryDto.ProgressNoteId == 0 ? null : addSocialHistoryRequestDto.educationalWorkHistoryDto.ProgressNoteId;
                        educationalWorkHistory.EducationalWorkHistoryId = 0;

                        await _dbContext.Set<EducationalWorkHistory>().AddAsync(educationalWorkHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                }

                //AddUpdate DevelopmentalHistory
                if (addSocialHistoryRequestDto.developmentalHistoryDto != null)
                {

                    var dbRes = await _dbContext.Set<DevelopmentalHistory>().FirstOrDefaultAsync(x => x.ClientId == addSocialHistoryRequestDto.developmentalHistoryDto.ClientId);// && (addSocialHistoryRequestDto.developmentalHistoryDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addSocialHistoryRequestDto.developmentalHistoryDto.ProgressNoteId));
                    if (dbRes != null)
                    {
                        dbRes.BoarnAndRaised = addSocialHistoryRequestDto.developmentalHistoryDto.BoarnAndRaised;
                        dbRes.WhoRaised = addSocialHistoryRequestDto.developmentalHistoryDto.WhoRaised;
                        dbRes.ComplicationAtBirth = addSocialHistoryRequestDto.developmentalHistoryDto.ComplicationAtBirth;
                        dbRes.MilestoneDelays = addSocialHistoryRequestDto.developmentalHistoryDto.MilestoneDelays;
                        dbRes.NumberOfSibling = addSocialHistoryRequestDto.developmentalHistoryDto.NumberOfSibling;
                        dbRes.Birthplace = addSocialHistoryRequestDto.developmentalHistoryDto.Birthplace;

                        _dbContext.Set<DevelopmentalHistory>().Update(dbRes);
                        await _dbContext.SaveChangesAsync();
                    }

                    else
                    {
                        DevelopmentalHistory developmentalHistory = addSocialHistoryRequestDto.developmentalHistoryDto.Adapt<DevelopmentalHistory>();
                        developmentalHistory.CreatedOn = DateTime.Now;
                        developmentalHistory.ProgressNoteId = addSocialHistoryRequestDto.developmentalHistoryDto.ProgressNoteId == 0 ? null : addSocialHistoryRequestDto.developmentalHistoryDto.ProgressNoteId;
                        developmentalHistory.DevelopmentalHistoryId = 0;

                        await _dbContext.Set<DevelopmentalHistory>().AddAsync(developmentalHistory);
                        await _dbContext.SaveChangesAsync();
                    }
                }

                //AddUpdate HistoryOfAbuse
                if (addSocialHistoryRequestDto.historyOfAbuseDto != null)
                {

                    var dbRes = await _dbContext.Set<HistoryOfAbuse>().FirstOrDefaultAsync(x => x.ClientId == addSocialHistoryRequestDto.historyOfAbuseDto.ClientId);// && (addSocialHistoryRequestDto.historyOfAbuseDto.ProgressNoteId == 0 ? x.ProgressNoteId == null : x.ProgressNoteId == addSocialHistoryRequestDto.historyOfAbuseDto.ProgressNoteId));
                    if (dbRes != null)
                    {
                        dbRes.LastModifiedOn = DateTime.Now;
                        dbRes.PhysicalAbuse = addSocialHistoryRequestDto.historyOfAbuseDto.PhysicalAbuse;
                        dbRes.EmotionalAbuseWhoRaised = addSocialHistoryRequestDto.historyOfAbuseDto.EmotionalAbuseWhoRaised;
                        dbRes.SexualAbuse = addSocialHistoryRequestDto.historyOfAbuseDto.SexualAbuse;
                        dbRes.OtherAbuse = addSocialHistoryRequestDto.historyOfAbuseDto.OtherAbuse;

                        _dbContext.Set<HistoryOfAbuse>().Update(dbRes);
                        await _dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        HistoryOfAbuse historyOfAbuse = addSocialHistoryRequestDto.historyOfAbuseDto.Adapt<HistoryOfAbuse>();
                        historyOfAbuse.CreatedOn = DateTime.Now;
                        historyOfAbuse.ProgressNoteId = addSocialHistoryRequestDto.historyOfAbuseDto.ProgressNoteId == 0 ? null : addSocialHistoryRequestDto.historyOfAbuseDto.ProgressNoteId;
                        historyOfAbuse.HistoryOfAbuseId = 0;

                        await _dbContext.Set<HistoryOfAbuse>().AddAsync(historyOfAbuse);
                        await _dbContext.SaveChangesAsync();
                    }
                }
                return AppResponse.Success("", CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);

            }
            else
            {
                return AppResponse.Success("", CommonMessageTemplates.DoesNotExists, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<SocialHistoryDto>> GetSocialHistoryById(int ClientId)
        {
            SocialHistoryDto returnSocialHistory = new SocialHistoryDto();
            try
            {
                //otherSocialHistory
                var otherSocialHistory = await _dbContext.Set<OtherSocialHistory>().FirstOrDefaultAsync(x => x.ClientId == ClientId);// && x.ProgressNoteId == null);
                if (otherSocialHistory != null)
                {
                    returnSocialHistory.otherSocialHistoryDto = otherSocialHistory.Adapt<OtherSocialHistoryDto>();
                }
                //relationShipHistory
                var relationShipHistory = await _dbContext.Set<RelationShipHistory>().FirstOrDefaultAsync(x => x.ClientId == ClientId); //&& x.ProgressNoteId == null);
                if (relationShipHistory != null)
                {
                    returnSocialHistory.relationShipHistoryDto = relationShipHistory.Adapt<RelationShipHistoryDto>();
                }
                //historyOfAbuse
                var historyOfAbuse = await _dbContext.Set<HistoryOfAbuse>().FirstOrDefaultAsync(x => x.ClientId == ClientId);// && x.ProgressNoteId == null);
                if (historyOfAbuse != null)
                {
                    returnSocialHistory.historyOfAbuseDto = historyOfAbuse.Adapt<HistoryOfAbuseDto>();
                }
                // developmentalHistory
                var developmentalHistory = await _dbContext.Set<DevelopmentalHistory>().FirstOrDefaultAsync(x => x.ClientId == ClientId);// && x.ProgressNoteId == null);
                if (developmentalHistory != null)
                {
                    returnSocialHistory.developmentalHistoryDto = developmentalHistory.Adapt<DevelopmentalHistoryDto>();
                }
                //educationalWorkHistory
                var educationalWorkHistory = await _dbContext.Set<EducationalWorkHistory>().FirstOrDefaultAsync(x => x.ClientId == ClientId);// && x.ProgressNoteId == null);
                if (educationalWorkHistory != null)
                {
                    returnSocialHistory.educationalWorkHistoryDto = educationalWorkHistory.Adapt<EducationalWorkHistoryDto>();
                }

                return AppResponse.Success(returnSocialHistory, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            catch (Exception ex)
            {
                return AppResponse.Fail<SocialHistoryDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }

        /*private async Task<MessageDto> CreateSummaryOtherSocialHistory(SocialHistoryDto data)
        {
            var summaryData = System.IO.File.ReadAllText(_env.WebRootPath + "/Template/SocialHistory.txt");

            summaryData = summaryData.Replace("{{Firearms}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.AccessToFirearms) ? data.otherSocialHistoryDto.AccessToFirearms : "None");
            summaryData = summaryData.Replace("{{Religious}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.ReligiousPrefrence) ? data.otherSocialHistoryDto.ReligiousPrefrence : "None");
            summaryData = summaryData.Replace("{{LegalProblems}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.LegalProblems) ? data.otherSocialHistoryDto.LegalProblems : "None");
            summaryData = summaryData.Replace("{{PertinentInformation}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.OtherPatientInformaion) ? data.otherSocialHistoryDto.OtherPatientInformaion : "None");
            summaryData = summaryData.Replace("{{Stressors}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.SignificantChange) ? data.otherSocialHistoryDto.SignificantChange : "None");
            summaryData = summaryData.Replace("{{MaritalStatus}}", !string.IsNullOrEmpty(data.relationShipHistoryDto.MaterialStatus) ? data.relationShipHistoryDto.MaterialStatus : "None");

            summaryData = summaryData.Replace("{{Hobbies}}", !string.IsNullOrEmpty(data.otherSocialHistoryDto.Hobbies) ? data.otherSocialHistoryDto.Hobbies : "None");

            summaryData = summaryData.Replace("{{ChildrenAges}}", !string.IsNullOrEmpty(data.relationShipHistoryDto.NumberOfChildren) ? data.relationShipHistoryDto.NumberOfChildren : "None");
            summaryData = summaryData.Replace("{{Currentliving}}", !string.IsNullOrEmpty(data.relationShipHistoryDto.CurrentLiving) ? data.relationShipHistoryDto.CurrentLiving : "None");

            summaryData = summaryData.Replace("{{Education}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.HighestEducation) ? data.educationalWorkHistoryDto.HighestEducation : "None");
            summaryData = summaryData.Replace("{{CurrentEmployment}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.CurrentEmployment) ? data.educationalWorkHistoryDto.CurrentEmployment : "None");
            summaryData = summaryData.Replace("{{PreviousEmployment}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.PreviousEmployment) ? data.educationalWorkHistoryDto.PreviousEmployment : "None");
            summaryData = summaryData.Replace("{{MilitaryExperience}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.MilitaryExperience) ? data.educationalWorkHistoryDto.MilitaryExperience : "None");

            summaryData = summaryData.Replace("{{SchoolSocialExperience}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.SchoolSocialExperience) ? data.educationalWorkHistoryDto.SchoolSocialExperience : "None");

            summaryData = summaryData.Replace("{{AcademicPerformance}}", !string.IsNullOrEmpty(data.educationalWorkHistoryDto.AcademicPerformance) ? data.educationalWorkHistoryDto.AcademicPerformance : "None");

            summaryData = summaryData.Replace("{{BornRaised}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.BoarnAndRaised) ? data.developmentalHistoryDto.BoarnAndRaised : "None");
            summaryData = summaryData.Replace("{{Raised}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.WhoRaised) ? data.developmentalHistoryDto.WhoRaised : "None");
            summaryData = summaryData.Replace("{{MilestoneDelays}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.MilestoneDelays) ? data.developmentalHistoryDto.MilestoneDelays : "None");
            summaryData = summaryData.Replace("{{Complications}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.ComplicationAtBirth) ? data.developmentalHistoryDto.ComplicationAtBirth : "None");
            summaryData = summaryData.Replace("{{Siblings}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.NumberOfSibling) ? data.developmentalHistoryDto.NumberOfSibling : "None");

            summaryData = summaryData.Replace("{{Birthplace}}", !string.IsNullOrEmpty(data.developmentalHistoryDto.Birthplace) ? data.developmentalHistoryDto.Birthplace : "None");

            summaryData = summaryData.Replace("{{PhysicalAbuse}}", !string.IsNullOrEmpty(data.historyOfAbuseDto.PhysicalAbuse) ? data.historyOfAbuseDto.PhysicalAbuse : "None");
            summaryData = summaryData.Replace("{{EmotionalAbuse}}", !string.IsNullOrEmpty(data.historyOfAbuseDto.EmotionalAbuse) ? data.historyOfAbuseDto.EmotionalAbuse : "None");
            summaryData = summaryData.Replace("{{OtherAbuse}}", !string.IsNullOrEmpty(data.historyOfAbuseDto.OtherAbuse) ? data.historyOfAbuseDto.OtherAbuse : "None");
            summaryData = summaryData.Replace("{{SexualAbuse}}", !string.IsNullOrEmpty(data.historyOfAbuseDto.SexualAbuse) ? data.historyOfAbuseDto.SexualAbuse : "None");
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
