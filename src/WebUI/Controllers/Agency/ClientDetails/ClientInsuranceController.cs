using App.Core.Interfaces.Agency.ClientDetails;
using App.Core.Models.Agency.ClientDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.ClientDetails
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class ClientInsuranceController : ControllerBase
    {
        private readonly ILogger<ClientInsuranceController> _logger;
        private readonly IClientInsuranceService _clientInsuranceService;

        public ClientInsuranceController(ILogger<ClientInsuranceController> logger, IClientInsuranceService clientInsuranceService)
        {
            _logger = logger;
            _clientInsuranceService = clientInsuranceService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientInsurance([FromBody] ClientInsuranceDto request)
        {
            var result = await _clientInsuranceService.AddUpdateClientInsurance(request);

            return Ok(result);
        }
        [HttpGet("[action]/{clientId}/{InsuranceTypeId}")]
        public async Task<IActionResult> GetClientInsurancebyId(int clientId, int InsuranceTypeId)
        {
            var result = await _clientInsuranceService.GetClientInsurancebyId(clientId, InsuranceTypeId);

            return Ok(result);
        }

        [HttpGet("[action]/{clientId}")]
        public async Task<IActionResult> GetInsuredPersonInfoById(int clientId)
        {
            var result = await _clientInsuranceService.GetInsuredPersonInfoById(clientId);

            return Ok(result);
        }
    }
}
