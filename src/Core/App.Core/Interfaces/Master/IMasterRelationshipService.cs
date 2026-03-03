using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterRelationshipService
    {
        Task<AppResponse<MasterRelationshipDto>> AddMasterRelationship(MasterRelationshipDto model);
        Task<AppResponse<MasterRelationshipDto>> UpdateMasterRelationship(MasterRelationshipDto model);
        Task<PagedResultDto<MasterRelationshipDto>> GetMasterRelationshipList(PageFilterDto model);
        Task<AppResponse<MasterRelationshipDto>> GetMasterRelationshipById(int id);
        Task<AppResponse> DeleteMasterRelationship(int id);
    }
}
