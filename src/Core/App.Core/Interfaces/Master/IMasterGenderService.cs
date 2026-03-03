using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterGenderService
    {
        Task<AppResponse<MasterGenderDto>> AddMasterGender(MasterGenderDto model);
        Task<AppResponse<MasterGenderDto>> UpdateMasterGender(MasterGenderDto model);
        Task<PagedResultDto<MasterGenderDto>> GetMasterGenderList(PageFilterDto model);
        Task<AppResponse<MasterGenderDto>> GetMasterGenderById(int id);
        Task<AppResponse> DeleteMasterGender(int id);
    }
}