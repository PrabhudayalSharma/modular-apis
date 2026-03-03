using App.Common.Models;
using App.Core.Models.Patient.OrgClientDocuments;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IOrgClientDocumentsService
    {
        Task<AppResponse<OrgClientsDocumentsDto>> AddUpdateDeleteOrgClientDocuments(OrgClientsDocumentsDto clientDto);
        Task<PagedResultDto<OrgClientDocumentsResponseDto>> GetAllOrgClientDocumentsList(PageFilterDto request, int clientId, int documentypeId, int orgMemberId);
        Task<AppResponse<OrgClientDocumentsResponseDto>> GetOrgClientDocumentsById(int ClientDocId);
    }
}
