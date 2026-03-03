using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IExaminationTypeService
    {
        Task<AppResponse<ExaminationTypeDto>> AddExaminationType(ExaminationTypeDto model);
        Task<AppResponse<ExaminationTypeDto>> UpdateExaminationType(ExaminationTypeDto model);
        Task<PagedResultDto<ExaminationTypeDto>> GetExaminationTypeList(PageFilterDto model);
        Task<AppResponse<ExaminationTypeDto>> GetExaminationTypeById(int id);
        Task<AppResponse> DeleteExaminationType(int id);
    }
}