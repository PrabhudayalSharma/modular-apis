using App.Common.Models;
using App.Core.Models.Agency;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IMembersDocumentService
    {
        Task<AppResponse<MembersDocumentsDto>> AddUpdateMemberDocuments(MembersDocumentsDto MembersDocumentsDto);
        Task<PagedResultDto<MembersDocumentsResponse>> GetMemberDocumentsById(int agencyMembeDocId);
    }
}
