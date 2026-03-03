using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterCardTypeService
    {
        Task<AppResponse<MasterCardTypeDto>> AddMasterCardType(MasterCardTypeDto model);
        Task<AppResponse<MasterCardTypeDto>> UpdateMasterCardType(MasterCardTypeDto model);
        Task<PagedResultDto<MasterCardTypeDto>> GetMasterCardTypeList(PageFilterDto model);
        Task<AppResponse<MasterCardTypeDto>> GetMasterCardTypeById(int id);
        Task<AppResponse> DeleteMasterCardType(int id);
    }
}