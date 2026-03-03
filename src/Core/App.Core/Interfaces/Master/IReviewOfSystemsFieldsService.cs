using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IReviewOfSystemsFieldsService
    {
        Task<AppResponse<ReviewOfSystemsFieldsDto>> AddReviewOfSystemsFields(ReviewOfSystemsFieldsDto model);
        Task<AppResponse<ReviewOfSystemsFieldsDto>> UpdateReviewOfSystemsFields(ReviewOfSystemsFieldsDto model);
        Task<PagedResultDto<ReviewOfSystemsFieldsDto>> GetReviewOfSystemsFieldsList(PageFilterDto model);
        Task<AppResponse<ReviewOfSystemsFieldsDto>> GetReviewOfSystemsFieldsById(int id);
        Task<AppResponse> DeleteReviewOfSystemsFields(int id);
    }
}