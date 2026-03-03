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
    public class MasterMaritalStatusController : ControllerBase
    {
        private readonly ILogger<MasterMaritalStatusController> _logger;
        private readonly IMasterMaritalStatusService _masterMaritalStatusService;

        public MasterMaritalStatusController
        (
            ILogger<MasterMaritalStatusController> logger,
            IMasterMaritalStatusService masterMaritalStatusService
        )
        {
            _logger = logger;
            _masterMaritalStatusService = masterMaritalStatusService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterMaritalStatus(MasterMaritalStatusDto model)
        {
            var result = await _masterMaritalStatusService.AddMasterMaritalStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterMaritalStatus(MasterMaritalStatusDto model)
        {
            var result = await _masterMaritalStatusService.UpdateMasterMaritalStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterMaritalStatusList(PageFilterDto model)
        {
            var result = await _masterMaritalStatusService.GetMasterMaritalStatusList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterMaritalStatusById(int id)
        {
            var result = await _masterMaritalStatusService.GetMasterMaritalStatusById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterMaritalStatus(int id)
        {
            var result = await _masterMaritalStatusService.DeleteMasterMaritalStatus(id);

            return Ok(result);
        }
    }
}