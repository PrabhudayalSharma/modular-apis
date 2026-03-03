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
    public class ClientAddressAndContactController : ControllerBase
    {
        private readonly ILogger<ClientAddressAndContactController> _logger;
        private readonly IClientAddressAndContactService _clientAddressAndContactService;

        public ClientAddressAndContactController(ILogger<ClientAddressAndContactController> logger, IClientAddressAndContactService clientAddressAndContactService)
        {
            _logger = logger;
            _clientAddressAndContactService = clientAddressAndContactService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientAddressAndContactInfo([FromBody] ClientAddressContactDto request)
        {
            var result = await _clientAddressAndContactService.AddUpdateClientAddressAndContactInfo(request);

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetClientAddressContactInfoById(int clientId)
        {
            var result = await _clientAddressAndContactService.GetClientAddressContactInfoById(clientId);

            return Ok(result);
        }
    }
}
