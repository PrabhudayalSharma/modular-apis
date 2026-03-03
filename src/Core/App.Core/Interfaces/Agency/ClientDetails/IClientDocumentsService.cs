using App.Common.Models;
using App.Core.Models.Agency.ClientDetails;
using Domain.Entities.Patient;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.ClientDetails
{
    public interface IClientDocumentsService
    {
        Task<AppResponse<ClientDocuments>> AddUpdateClientDocuments(ClientsDocumentsDto clientsDocumentsDto);
        Task<PagedResultDto<ClientsDocumentsDto>> GetClientDocList(int clientID, int documentTypeId, PageFilterDto filter);
        Task<AppResponse<ClientsDocumentsDto>> GetClientDocumentById(int clientDocId);
    }
}
