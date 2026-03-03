using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IInterventionFieldsService
    {
        Task<AppResponse<InterventionFieldsDto>> AddInterventionFields(InterventionFieldsDto model);
        Task<AppResponse<InterventionFieldsDto>> UpdateInterventionFields(InterventionFieldsDto model);
        Task<PagedResultDto<InterventionFieldsDto>> GetInterventionFieldsList(PageFilterDto model);
        Task<AppResponse<InterventionFieldsDto>> GetInterventionFieldsById(int id);
        Task<AppResponse> DeleteInterventionFields(int id);
    }
}