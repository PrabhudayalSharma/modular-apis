using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDiagnosisDiseaseService
    {
        Task<AppResponse<MasterDiagnosisDiseaseDto>> AddMasterDiagnosisDisease(MasterDiagnosisDiseaseDto model);
        Task<AppResponse<MasterDiagnosisDiseaseDto>> UpdateMasterDiagnosisDisease(MasterDiagnosisDiseaseDto model);
        Task<PagedResultDto<MasterDiagnosisDiseaseDto>> GetMasterDiagnosisDiseaseList(PageFilterDto model);
        Task<AppResponse<MasterDiagnosisDiseaseDto>> GetMasterDiagnosisDiseaseById(int id);
        Task<AppResponse> DeleteMasterDiagnosisDisease(int id);
    }
}