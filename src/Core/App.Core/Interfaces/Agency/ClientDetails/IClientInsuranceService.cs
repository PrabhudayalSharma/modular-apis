using App.Common.Models;
using App.Core.Models.Agency.ClientDetails;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency.ClientDetails
{
    public interface IClientInsuranceService
    {
        Task<AppResponse<ClientInsuranceDto>> AddUpdateClientInsurance(ClientInsuranceDto clientInsuranceDto);
        Task<AppResponse<ClientInsuranceResponseDto>> GetClientInsurancebyId(int clientid, int InsuranceTypeId);
        Task<AppResponse<InsuredPersonResponseDto>> GetInsuredPersonInfoById(int clientid);
    }
}
