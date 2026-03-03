using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterLabsTestTypeService
    {
        Task<AppResponse<MasterLabsTestTypeDto>> AddMasterLabsTestType(MasterLabsTestTypeDto model);
        Task<AppResponse<MasterLabsTestTypeDto>> UpdateMasterLabsTestType(MasterLabsTestTypeDto model);
        Task<PagedResultDto<MasterLabsTestTypeDto>> GetMasterLabsTestTypeList(PageFilterDto model);
        Task<AppResponse<MasterLabsTestTypeDto>> GetMasterLabsTestTypeById(int id);
        Task<AppResponse> DeleteMasterLabsTestType(int id);
    }
}