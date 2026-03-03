using App.Common.Models;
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
    public class ClientDemographicsController : ControllerBase
    {
        private readonly ILogger<ClientDemographicsController> _logger;
        private readonly IManageClientSevice _manageClientSevice;

        public ClientDemographicsController(ILogger<ClientDemographicsController> logger, IManageClientSevice manageClientSevice)
        {
            _logger = logger;
            _manageClientSevice = manageClientSevice;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientInfo([FromBody] ClientInfoDto request)
        {
            var result = await _manageClientSevice.AddUpdateClientInfo(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllClientInfo([FromBody] PageFilterDto filter)
        {
            var result = await _manageClientSevice.GetAllClientInfo(filter);

            return Ok(result);
        }

        [HttpGet("[action]/{clientId}")]
        public async Task<IActionResult> GetClientInfoById(int clientId)
        {
            var result = await _manageClientSevice.GetClientInfoById(clientId);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllClientInfoAndInsuranceDetails(ClientsInfofilterDto filter)
        {
            var result = await _manageClientSevice.GetAllClientInfoAndInsuranceDetails(filter);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveClient(ClientRequestActiveDto request)
        {
            var result = await _manageClientSevice.SetActiveInactiveClient(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> HasPortalAccess(ClientPortalAccessDto request)
        {
            var result = await _manageClientSevice.HasPortalAccess(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SendClientCredentialsMail(SendClientCredRequestDto request)
        {
            var result = await _manageClientSevice.SendClientCredentialsMail(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetClientAccountLockStatus(ClientRequestLockDto request)
        {
            var result = await _manageClientSevice.SetClientAccountLockStatus(request);
            return Ok(result);
        }

        [HttpGet("[action]/{imageurl}/{userId}")]
        public async Task<IActionResult> GetImageData(string imageurl, int userId)
        {
            var result = await _manageClientSevice.GetImageData(imageurl, userId);
            return Ok(new { path = result });
        }

    }
}