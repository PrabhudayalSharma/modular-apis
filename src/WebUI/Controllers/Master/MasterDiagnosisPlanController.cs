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
    public class MasterDiagnosisPlanController : ControllerBase
    {
        private readonly ILogger<MasterDiagnosisPlanController> _logger;
        private readonly IMasterDiagnosisPlanService _masterDiagnosisPlanService;

        public MasterDiagnosisPlanController
        (
            ILogger<MasterDiagnosisPlanController> logger,
            IMasterDiagnosisPlanService masterDiagnosisPlanService
        )
        {
            _logger = logger;
            _masterDiagnosisPlanService = masterDiagnosisPlanService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDiagnosisPlan(MasterDiagnosisPlanDto model)
        {
            var result = await _masterDiagnosisPlanService.AddMasterDiagnosisPlan(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDiagnosisPlan(MasterDiagnosisPlanDto model)
        {
            var result = await _masterDiagnosisPlanService.UpdateMasterDiagnosisPlan(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDiagnosisPlanList(PageFilterDto model)
        {
            var result = await _masterDiagnosisPlanService.GetMasterDiagnosisPlanList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDiagnosisPlanById(int id)
        {
            var result = await _masterDiagnosisPlanService.GetMasterDiagnosisPlanById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDiagnosisPlan(int id)
        {
            var result = await _masterDiagnosisPlanService.DeleteMasterDiagnosisPlan(id);

            return Ok(result);
        }
    }
}