using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterDocumentTypeService
    {
        Task<AppResponse<MasterDocumentTypeDto>> AddMasterDocumentType(MasterDocumentTypeDto model);
        Task<AppResponse<MasterDocumentTypeDto>> UpdateMasterDocumentType(MasterDocumentTypeDto model);
        Task<PagedResultDto<MasterDocumentTypeDto>> GetMasterDocumentTypeList(PageFilterDto model);
        Task<AppResponse<MasterDocumentTypeDto>> GetMasterDocumentTypeById(int id);
        Task<AppResponse> DeleteMasterDocumentType(int id);
    }
}