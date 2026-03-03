using App.Common.Models;
using App.Core.Models.Agency.ClientDetails;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.ClientDetails
{
    public interface IClientAddressAndContactService
    {
        Task<AppResponse<ClientAddressContactDto>> AddUpdateClientAddressAndContactInfo(ClientAddressContactDto clientAddressAndContctDto);
        Task<AppResponse<ClientAddressContactDto>> GetClientAddressContactInfoById(int clientid);
    }
}
