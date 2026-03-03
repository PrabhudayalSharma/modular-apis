using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterICDCodeService
    {
        Task<AppResponse<MasterICDCodeDto>> AddMasterICDCode(MasterICDCodeDto model);
        Task<AppResponse<MasterICDCodeDto>> UpdateMasterICDCode(MasterICDCodeDto model);
        Task<PagedResultDto<MasterICDCodeDto>> GetMasterICDCodeList(PageFilterDto model);
        Task<AppResponse<MasterICDCodeDto>> GetMasterICDCodeById(int id);
        Task<AppResponse> DeleteMasterICDCode(int id);
    }
}
