using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterModalityService
    {
        Task<AppResponse<MasterModalityDto>> AddMasterModality(MasterModalityDto model);
        Task<AppResponse<MasterModalityDto>> UpdateMasterModality(MasterModalityDto model);
        Task<PagedResultDto<MasterModalityDto>> GetMasterModalityList(PageFilterDto model);
        Task<AppResponse<MasterModalityDto>> GetMasterModalityById(int id);
        Task<AppResponse> DeleteMasterModality(int id);
    }
}