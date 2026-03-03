using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterRaceService
    {
        Task<AppResponse<MasterRaceDto>> AddMasterRace(MasterRaceDto model);
        Task<AppResponse<MasterRaceDto>> UpdateMasterRace(MasterRaceDto model);
        Task<PagedResultDto<MasterRaceDto>> GetMasterRaceList(PageFilterDto model);
        Task<AppResponse<MasterRaceDto>> GetMasterRaceById(int id);
        Task<AppResponse> DeleteMasterRace(int id);
    }
}