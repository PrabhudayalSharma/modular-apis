using App.Common.Models;
using App.Core.Models.Agency.Diagnosis;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgClientDiagnosisService
    {
        Task<AppResponse<DiagnosisDto>> AddUpdateDeleteClientDiagnosis(DiagnosisDto diagnosisDto);
        Task<AppResponse<StatusDiseasePlanRequest>> SetStatusDiseasePlan(StatusDiseasePlanRequest statusDiseasePlanRequest);
        Task<PagedResultDto<DiagnosisDto>> GetAllClientDiagnosis(PageFilterDto filter, int ClientId);
        Task<AppResponse<DiagnosisDto>> GetClientDiagnosisById(int ClientDiagnosisId);
        Task<AppResponse<string>> SetActiveInactiveDiagnosis(DiagnosisActiveDto request);
    }
}
