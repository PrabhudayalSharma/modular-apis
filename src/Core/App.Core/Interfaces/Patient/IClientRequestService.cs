using App.Common.Models;
using App.Core.Models.Patient;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IClientRequestService
    {
        Task<AppResponse<ClientRequestDto>> AddUpdateClientRequest(ClientRequestDto clientRequestDto);
        Task<PagedResultDto<ClientResponseDto>> GetClientRequestList(PageFilterRequest filter);
        Task<AppResponse<ClientResponseDto>> GetClientRequestById(int clientRequestId);
    }
}
