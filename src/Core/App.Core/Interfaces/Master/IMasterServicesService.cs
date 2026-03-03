using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterServicesService
    {
        Task<AppResponse<MasterServicesDto>> AddMasterServices(MasterServicesDto model);
        Task<AppResponse<MasterServicesDto>> UpdateMasterServices(MasterServicesDto model);
        Task<PagedResultDto<MasterServicesDto>> GetMasterServicesList(PageFilterDto model);
        Task<AppResponse<MasterServicesDto>> GetMasterServicesById(int id);
        Task<AppResponse> DeleteMasterServices(int id);
    }
}