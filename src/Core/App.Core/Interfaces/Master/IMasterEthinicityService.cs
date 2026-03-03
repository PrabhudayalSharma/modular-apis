using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterEthinicityService
    {
        Task<AppResponse<MasterEthinicityDto>> AddMasterEthinicity(MasterEthinicityDto model);
        Task<AppResponse<MasterEthinicityDto>> UpdateMasterEthinicity(MasterEthinicityDto model);
        Task<PagedResultDto<MasterEthinicityDto>> GetMasterEthinicityList(PageFilterDto model);
        Task<AppResponse<MasterEthinicityDto>> GetMasterEthinicityById(int id);
        Task<AppResponse> DeleteMasterEthinicity(int id);
    }
}