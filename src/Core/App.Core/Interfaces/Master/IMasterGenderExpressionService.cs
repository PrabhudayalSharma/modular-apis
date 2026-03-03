using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterGenderExpressionService
    {
        Task<AppResponse<MasterGenderExpressionDto>> AddMasterGenderExpression(MasterGenderExpressionDto model);
        Task<AppResponse<MasterGenderExpressionDto>> UpdateMasterGenderExpression(MasterGenderExpressionDto model);
        Task<PagedResultDto<MasterGenderExpressionDto>> GetMasterGenderExpressionList(PageFilterDto model);
        Task<AppResponse<MasterGenderExpressionDto>> GetMasterGenderExpressionById(int id);
        Task<AppResponse> DeleteMasterGenderExpression(int id);
    }
}