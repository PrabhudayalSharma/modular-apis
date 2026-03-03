using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Assessments;
using Domain.Entities.Progress;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class OrgClientAssessmentService : IOrgClientAssessmentService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<OrgClientAssessmentService> _logger;

        public OrgClientAssessmentService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             ILogger<OrgClientAssessmentService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;

        }
        public async Task<AppResponse<AssessmentDto>> AddUpdateDeleteAssessment(AssessmentDto assessmentDto)
        {
            var assessment = await _dbContext.Set<Assessment>().FirstOrDefaultAsync(x => x.ClientId == assessmentDto.ClientId && x.ProgressNotesId == 0);
            Assessment dbAssessment = new Assessment();
            if (assessment == null)
            {
                Assessment assessment1 = new Assessment
                {
                    ClientId = assessmentDto.ClientId,
                    IsPsychotropicMedication = assessmentDto.IsPsychotropicMedication == null ? false : assessmentDto.IsPsychotropicMedication,
                    MdNarrativeSummary = "",
                    DiagnosisNarative = "",
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = assessmentDto.IsActive,
                    IsDeleted = assessmentDto.IsDeleted
                };
                if ((bool)assessmentDto.isFromMedecation)
                {
                    assessment1.MdNarrativeSummary = assessmentDto.MdNarrativeSummary == null ? "" : assessmentDto.MdNarrativeSummary;
                    assessment1.IsknownAllergies = assessmentDto.IsknownAllergies == null ? false : assessmentDto.IsknownAllergies;
                }
                else
                {
                    assessment1.DiagnosisNarative = assessmentDto.DiagnosisNarative == null ? "" : assessmentDto.DiagnosisNarative;
                }

                dbAssessment = assessment1.Adapt<Assessment>();
                await _dbContext.Set<Assessment>().AddAsync(dbAssessment);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(assessmentDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                dbAssessment = await _dbContext.Set<Assessment>().FirstOrDefaultAsync(x => x.ClientId == assessmentDto.ClientId);
                if (assessmentDto.IsDeleted == true)
                {
                    _dbContext.Set<Assessment>().Remove(dbAssessment);
                    await _dbContext.SaveChangesAsync();
                    return AppResponse.Success(assessmentDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }

                assessment.IsPsychotropicMedication = assessmentDto.IsPsychotropicMedication == null ? assessment.IsPsychotropicMedication : assessmentDto.IsPsychotropicMedication;
                assessment.IsActive = assessmentDto.IsActive;
                assessment.IsDeleted = assessmentDto.IsDeleted;
                if ((bool)assessmentDto.isFromMedecation)
                {
                    assessment.MdNarrativeSummary = assessmentDto.MdNarrativeSummary == null ? assessment.MdNarrativeSummary : assessmentDto.MdNarrativeSummary;
                    assessment.IsknownAllergies = assessmentDto.IsknownAllergies == null ? assessment.IsknownAllergies : assessmentDto.IsknownAllergies;
                }
                else
                {
                    assessment.DiagnosisNarative = assessmentDto.DiagnosisNarative == null ? assessment.DiagnosisNarative : assessmentDto.DiagnosisNarative;
                }
            };
            _dbContext.Set<Assessment>().Update(assessment);
            await _dbContext.SaveChangesAsync();
            return AppResponse.Success(assessmentDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);

        }
    }
}
