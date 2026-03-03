using App.Common.Models;
using App.Core.Models.Agency.ClientDetails;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.ClientDetails
{
    public interface IManageClientSevice
    {
        Task<AppResponse<ClientInfoDto>> AddUpdateClientInfo(ClientInfoDto clientInfoDto);
        Task<PagedResultDto<ClientInfoDto>> GetAllClientInfo(PageFilterDto request);
        Task<AppResponse<ClientInfoDto>> GetClientInfoById(int clientid);
        Task<PagedResultDto<ClientInfoAndInsuranceResponse>> GetAllClientInfoAndInsuranceDetails(ClientsInfofilterDto request);
        Task<AppResponse<string>> SetActiveInactiveClient(ClientRequestActiveDto request);
        Task<AppResponse<string>> HasPortalAccess(ClientPortalAccessDto request);
        Task<AppResponse> SendClientCredentialsMail(SendClientCredRequestDto request);
        Task<AppResponse<string>> SetClientAccountLockStatus(ClientRequestLockDto request);
        Task<string> GetImageData(string filename, int userId);

    }
}
