using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterScreeningTypeService
    {
        Task<AppResponse<MasterScreeningTypeDto>> AddMasterScreeningType(MasterScreeningTypeDto model);
        Task<AppResponse<MasterScreeningTypeDto>> UpdateMasterScreeningType(MasterScreeningTypeDto model);
        Task<PagedResultDto<MasterScreeningTypeDto>> GetMasterScreeningTypeList(PageFilterDto model);
        Task<AppResponse<MasterScreeningTypeDto>> GetMasterScreeningTypeById(int id);
        Task<AppResponse> DeleteMasterScreeningType(int id);
    }
}