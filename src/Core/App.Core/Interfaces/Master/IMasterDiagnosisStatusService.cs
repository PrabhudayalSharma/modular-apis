using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDiagnosisStatusService
    {
        Task<AppResponse<MasterDiagnosisStatusDto>> AddMasterDiagnosisStatus(MasterDiagnosisStatusDto model);
        Task<AppResponse<MasterDiagnosisStatusDto>> UpdateMasterDiagnosisStatus(MasterDiagnosisStatusDto model);
        Task<PagedResultDto<MasterDiagnosisStatusDto>> GetMasterDiagnosisStatusList(PageFilterDto model);
        Task<AppResponse<MasterDiagnosisStatusDto>> GetMasterDiagnosisStatusById(int id);
        Task<AppResponse> DeleteMasterDiagnosisStatus(int id);
    }
}