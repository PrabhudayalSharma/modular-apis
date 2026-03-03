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
    public class MasterLateCancellationPlanController : ControllerBase
    {
        private readonly ILogger<MasterLateCancellationPlanController> _logger;
        private readonly IMasterLateCancellationPlanService _masterLateCancellationPlanService;

        public MasterLateCancellationPlanController
        (
            ILogger<MasterLateCancellationPlanController> logger,
            IMasterLateCancellationPlanService masterLateCancellationPlanService
        )
        {
            _logger = logger;
            _masterLateCancellationPlanService = masterLateCancellationPlanService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterLateCancellationPlan(MasterLateCancellationPlanDto model)
        {
            var result = await _masterLateCancellationPlanService.AddMasterLateCancellationPlan(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterLateCancellationPlan(MasterLateCancellationPlanDto model)
        {
            var result = await _masterLateCancellationPlanService.UpdateMasterLateCancellationPlan(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterLateCancellationPlanList(PageFilterDto model)
        {
            var result = await _masterLateCancellationPlanService.GetMasterLateCancellationPlanList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterLateCancellationPlanById(int id)
        {
            var result = await _masterLateCancellationPlanService.GetMasterLateCancellationPlanById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterLateCancellationPlan(int id)
        {
            var result = await _masterLateCancellationPlanService.DeleteMasterLateCancellationPlan(id);

            return Ok(result);
        }
    }
}