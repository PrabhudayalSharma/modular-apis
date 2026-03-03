using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterModifiersService
    {
        Task<AppResponse<MasterModifiersDto>> AddMasterModifiers(MasterModifiersDto model);
        Task<AppResponse<MasterModifiersDto>> UpdateMasterModifiers(MasterModifiersDto model);
        Task<PagedResultDto<MasterModifiersDto>> GetMasterModifiersList(PageFilterDto model);
        Task<AppResponse<MasterModifiersDto>> GetMasterModifiersById(int id);
        Task<AppResponse> DeleteMasterModifiers(int id);
    }
}