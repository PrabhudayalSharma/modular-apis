using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterIllnessAndSymptomsService
    {
        Task<AppResponse<MasterIllnessAndSymptomsDto>> AddMasterIllnessAndSymptoms(MasterIllnessAndSymptomsDto model);
        Task<AppResponse<MasterIllnessAndSymptomsDto>> UpdateMasterIllnessAndSymptoms(MasterIllnessAndSymptomsDto model);
        Task<PagedResultDto<MasterIllnessAndSymptomsDto>> GetMasterIllnessAndSymptomsList(PageFilterDto model);
        Task<AppResponse<MasterIllnessAndSymptomsDto>> GetMasterIllnessAndSymptomsById(int id);
        Task<AppResponse> DeleteMasterIllnessAndSymptoms(int id);
    }
}