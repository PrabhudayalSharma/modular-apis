using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterSpecialitysService
    {
        Task<AppResponse<MasterSpecialitysDto>> AddMasterSpecialitys(MasterSpecialitysDto model);
        Task<AppResponse<MasterSpecialitysDto>> UpdateMasterSpecialitys(MasterSpecialitysDto model);
        Task<PagedResultDto<MasterSpecialitysDto>> GetMasterSpecialitysList(PageFilterDto model);
        Task<AppResponse<MasterSpecialitysDto>> GetMasterSpecialitysById(int id);
        Task<AppResponse> DeleteMasterSpecialitys(int id);
    }
}