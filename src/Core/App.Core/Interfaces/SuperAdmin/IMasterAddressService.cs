using App.Common.Models;
using App.Core.Models.SuperAdmin;
using System.Threading.Tasks;

namespace App.Core.Interfaces.SuperAdmin
{
    public interface IMasterAddressService
    {
        Task<AppResponse<MasterAddressDto>> AddUpdateState(MasterAddressDto addressDto);

        Task<PagedResultDto<MasterAddressDto>> GetAllStateList(SearchFilterDto searchfilter);

        Task<AppResponse<MasterAddressDto>> AddUpdateCity(MasterAddressDto addressDto);

        Task<PagedResultDto<MasterAddressDto>> GetAllCityList(SearchFilterDto searchfilter);
        Task<AppResponse<MasterAddressDto>> AddUpdateCountry(MasterAddressDto addressDto);

        Task<PagedResultDto<MasterAddressDto>> GetAllCountryList(SearchFilterDto searchfilter);
        AppResponse<bool> EmailVerfication(EmailVerificarionDTO emailVerificarion);
    }
}
