using App.Common.Models;
using App.Core.Models.Agency.Payers;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IPayersService
    {
        Task<AppResponse<InsuranceCompaniesDto>> AddUpdateDeletePayerInfo(InsuranceCompaniesDto request);
        Task<PagedResultDto<InsuranceCompaniesResponseDto>> GetAllPayerInfoDetails(int OrgId, PageFilterDto filter);
        Task<AppResponse<InsuranceCompaniesResponseDto>> GetPayerInfoById(int insuranceCompanyId);
        Task<AppResponse<string>> SetActiveInactivePayer(SetActiveInactivePayer request);
        //Listing in dropdown
        Task<PagedResultDto<InsuranceCompaniesResponseDto>> GetPayerList();
    }
}
