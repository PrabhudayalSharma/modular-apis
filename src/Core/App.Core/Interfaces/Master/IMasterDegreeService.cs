using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDegreeService
    {
        Task<AppResponse<MasterDegreeDto>> AddMasterDegree(MasterDegreeDto model);
        Task<AppResponse<MasterDegreeDto>> UpdateMasterDegree(MasterDegreeDto model);
        Task<PagedResultDto<MasterDegreeDto>> GetMasterDegreeList(PageFilterDto model);
        Task<AppResponse<MasterDegreeDto>> GetMasterDegreeById(int id);
        Task<AppResponse> DeleteMasterDegree(int id);
    }
}