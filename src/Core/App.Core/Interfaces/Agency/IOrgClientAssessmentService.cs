using App.Common.Models;
using App.Core.Models.Agency.Assessments;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgClientAssessmentService
    {
        Task<AppResponse<AssessmentDto>> AddUpdateDeleteAssessment(AssessmentDto assessmentDto);
    }
}
