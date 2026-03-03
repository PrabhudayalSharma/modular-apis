using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterTerminationReasonService
    {
        Task<AppResponse<MasterTerminationReasonDto>> AddMasterTerminationReason(MasterTerminationReasonDto model);
        Task<AppResponse<MasterTerminationReasonDto>> UpdateMasterTerminationReason(MasterTerminationReasonDto model);
        Task<PagedResultDto<MasterTerminationReasonDto>> GetMasterTerminationReasonList(PageFilterDto model);
        Task<AppResponse<MasterTerminationReasonDto>> GetMasterTerminationReasonById(int id);
        Task<AppResponse> DeleteMasterTerminationReason(int id);
    }
}