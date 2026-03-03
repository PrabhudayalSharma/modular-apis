using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterPayRollgroupsService
    {
        Task<AppResponse<MasterPayRollgroupsDto>> AddMasterPayRollgroups(MasterPayRollgroupsDto model);
        Task<AppResponse<MasterPayRollgroupsDto>> UpdateMasterPayRollgroups(MasterPayRollgroupsDto model);
        Task<PagedResultDto<MasterPayRollgroupsDto>> GetMasterPayRollgroupsList(PageFilterDto model);
        Task<AppResponse<MasterPayRollgroupsDto>> GetMasterPayRollgroupsById(int id);
        Task<AppResponse> DeleteMasterPayRollgroups(int id);
    }
}