using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterColorsService
    {
        Task<AppResponse<MasterColorsDto>> AddMasterColors(MasterColorsDto model);
        Task<AppResponse<MasterColorsDto>> UpdateMasterColors(MasterColorsDto model);
        Task<PagedResultDto<MasterColorsDto>> GetMasterColorsList(PageFilterDto model);
        Task<AppResponse<MasterColorsDto>> GetMasterColorsById(int id);
        Task<AppResponse> DeleteMasterColors(int id);
    }
}