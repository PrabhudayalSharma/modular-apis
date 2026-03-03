using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterLanguageService
    {
        Task<AppResponse<MasterLanguageDto>> AddMasterLanguage(MasterLanguageDto model);
        Task<AppResponse<MasterLanguageDto>> UpdateMasterLanguage(MasterLanguageDto model);
        Task<PagedResultDto<MasterLanguageDto>> GetMasterLanguageList(PageFilterDto model);
        Task<AppResponse<MasterLanguageDto>> GetMasterLanguageById(int id);
        Task<AppResponse> DeleteMasterLanguage(int id);
    }
}