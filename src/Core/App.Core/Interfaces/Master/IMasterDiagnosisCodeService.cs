using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDiagnosisCodeService
    {
        Task<AppResponse<MasterDiagnosisCodeDto>> AddMasterDiagnosisCode(MasterDiagnosisCodeDto model);
        Task<AppResponse<MasterDiagnosisCodeDto>> UpdateMasterDiagnosisCode(MasterDiagnosisCodeDto model);
        Task<PagedResultDto<MasterDiagnosisCodeDto>> GetMasterDiagnosisCodeList(PageFilterDto model);
        Task<AppResponse<MasterDiagnosisCodeDto>> GetMasterDiagnosisCodeById(int id);
        Task<AppResponse> DeleteMasterDiagnosisCode(int id);
    }
}