using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterReferalSourceService
    {
        Task<AppResponse<MasterReferalSourceDto>> AddMasterReferalSource(MasterReferalSourceDto model);
        Task<AppResponse<MasterReferalSourceDto>> UpdateMasterReferalSource(MasterReferalSourceDto model);
        Task<PagedResultDto<MasterReferalSourceDto>> GetMasterReferalSourceList(PageFilterDto model);
        Task<AppResponse<MasterReferalSourceDto>> GetMasterReferalSourceById(int id);
        Task<AppResponse> DeleteMasterReferalSource(int id);
    }
}