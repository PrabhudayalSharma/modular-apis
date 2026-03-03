using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterPsychotherapyService
    {
        Task<AppResponse<MasterPsychotherapyDto>> AddMasterPsychotherapy(MasterPsychotherapyDto model);
        Task<AppResponse<MasterPsychotherapyDto>> UpdateMasterPsychotherapy(MasterPsychotherapyDto model);
        Task<PagedResultDto<MasterPsychotherapyDto>> GetMasterPsychotherapyList(PageFilterDto model);
        Task<AppResponse<MasterPsychotherapyDto>> GetMasterPsychotherapyById(int id);
        Task<AppResponse> DeleteMasterPsychotherapy(int id);
    }
}