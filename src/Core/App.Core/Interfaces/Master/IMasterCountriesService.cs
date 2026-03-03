using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMasterCountriesService
    {
        Task<AppResponse<MasterCountriesDto>> AddMasterCountries(MasterCountriesDto model);
        Task<AppResponse<MasterCountriesDto>> UpdateMasterCountries(MasterCountriesDto model);
        Task<PagedResultDto<MasterCountriesDto>> GetMasterCountriesList(PageFilterDto model);
        Task<AppResponse<MasterCountriesDto>> GetMasterCountriesById(int id);
        Task<AppResponse> DeleteMasterCountries(int id);
    }
}