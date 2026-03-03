using App.Common.Models;
using App.Core.Models.Agency.Allergy;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgClientAllergyService
    {
        Task<AppResponse<AllergyDto>> AddUpdateDeleteClientAllergy(AllergyDto allergyDto);
        Task<PagedResultDto<AllergyDto>> GetAllClientAllergy(PageFilterDto filter, int ClientId);
        Task<AppResponse<AllergyDto>> GetClientAllergyById(int clientAllergyId);
        Task<AppResponse<string>> SetActiveInactiveAllergy(AllergyActiveDto request);
    }
}
