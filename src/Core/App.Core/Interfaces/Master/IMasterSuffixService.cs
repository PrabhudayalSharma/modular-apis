using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterSuffixService
    {
        Task<AppResponse<MasterSuffixDto>> AddMasterSuffix(MasterSuffixDto model);
        Task<AppResponse<MasterSuffixDto>> UpdateMasterSuffix(MasterSuffixDto model);
        Task<PagedResultDto<MasterSuffixDto>> GetMasterSuffixList(PageFilterDto model);
        Task<AppResponse<MasterSuffixDto>> GetMasterSuffixById(int id);
        Task<AppResponse> DeleteMasterSuffix(int id);
    }
}