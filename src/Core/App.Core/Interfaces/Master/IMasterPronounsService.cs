using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterPronounsService
    {
        Task<AppResponse<MasterPronounsDto>> AddMasterPronouns(MasterPronounsDto model);
        Task<AppResponse<MasterPronounsDto>> UpdateMasterPronouns(MasterPronounsDto model);
        Task<PagedResultDto<MasterPronounsDto>> GetMasterPronounsList(PageFilterDto model);
        Task<AppResponse<MasterPronounsDto>> GetMasterPronounsById(int id);
        Task<AppResponse> DeleteMasterPronouns(int id);
    }
}