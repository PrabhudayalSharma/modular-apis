using App.Core.Interfaces.Patient;
using App.Core.Models.Patient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using WebUI.Controllers.Agency.Availability;


namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientRequestController : ControllerBase
    {
        private readonly ILogger<MembersAvailabilityController> _logger;
        private readonly IClientRequestService _clientRequestService;
        public ClientRequestController(ILogger<MembersAvailabilityController> logger, IClientRequestService clientRequestService)
        {
            _logger = logger;
            _clientRequestService = clientRequestService;
        }
        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientRequest([FromBody] ClientRequestDto request)
        {
            var result = await _clientRequestService.AddUpdateClientRequest(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetClientRequestList([FromBody] PageFilterRequest request)
        {
            var result = await _clientRequestService.GetClientRequestList(request);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClientRequestbyId(int id)
        {
            var result = await _clientRequestService.GetClientRequestById(id);
            return Ok(result);
        }
    }
}
