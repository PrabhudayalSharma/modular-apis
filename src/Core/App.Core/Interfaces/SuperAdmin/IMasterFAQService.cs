using App.Common.Models;
using App.Core.Models.SuperAdmin;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IMasterFAQService
    {
        Task<AppResponse<MasterFAQDto>> AddUpdateDeleteFAQS(MasterFAQDto request);
        Task<PagedResultDto<MasterFAQResponseDto>> GetAllFAQList(PageFilterDto request);
    }
}
