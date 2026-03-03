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
    public class MasterICDCodeController : ControllerBase
    {
        private readonly ILogger<MasterICDCodeController> _logger;
        private readonly IMasterICDCodeService _masterICDCodeService;

        public MasterICDCodeController
        (
            ILogger<MasterICDCodeController> logger,
            IMasterICDCodeService masterICDCodeService
        )
        {
            _logger = logger;
            _masterICDCodeService = masterICDCodeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterICDCode(MasterICDCodeDto model)
        {
            var result = await _masterICDCodeService.AddMasterICDCode(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterICDCode(MasterICDCodeDto model)
        {
            var result = await _masterICDCodeService.UpdateMasterICDCode(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterICDCodeList(PageFilterDto model)
        {
            var result = await _masterICDCodeService.GetMasterICDCodeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterICDCodeById(int id)
        {
            var result = await _masterICDCodeService.GetMasterICDCodeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterICDCode(int id)
        {
            var result = await _masterICDCodeService.DeleteMasterICDCode(id);

            return Ok(result);
        }
    }
}