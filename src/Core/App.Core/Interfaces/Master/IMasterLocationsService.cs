using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterLocationsService
    {
        Task<AppResponse<MasterLocationsDto>> AddMasterLocations(MasterLocationsDto model);
        Task<AppResponse<MasterLocationsDto>> UpdateMasterLocations(MasterLocationsDto model);
        Task<PagedResultDto<MasterLocationsDto>> GetMasterLocationsList(PageFilterDto model);
        Task<AppResponse<MasterLocationsDto>> GetMasterLocationsById(int id);
        Task<AppResponse> DeleteMasterLocations(int id);
    }
}