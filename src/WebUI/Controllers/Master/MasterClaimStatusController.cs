using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterClaimStatusController : ControllerBase
    {
        private readonly ILogger<MasterClaimStatusController> _logger;
        private readonly IMasterClaimStatusService _masterClaimStatusService;

        public MasterClaimStatusController
        (
            ILogger<MasterClaimStatusController> logger,
            IMasterClaimStatusService masterClaimStatusService
        )
        {
            _logger = logger;
            _masterClaimStatusService = masterClaimStatusService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterClaimStatus(MasterClaimStatusDto model)
        {
            var result = await _masterClaimStatusService.AddMasterClaimStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterClaimStatus(MasterClaimStatusDto model)
        {
            var result = await _masterClaimStatusService.UpdateMasterClaimStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterClaimStatusList(PageFilterDto model)
        {
            var result = await _masterClaimStatusService.GetMasterClaimStatusList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterClaimStatusById(int id)
        {
            var result = await _masterClaimStatusService.GetMasterClaimStatusById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterClaimStatus(int id)
        {
            var result = await _masterClaimStatusService.DeleteMasterClaimStatus(id);

            return Ok(result);
        }
    }
}