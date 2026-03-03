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
    public class MasterRecurringScheduleController : ControllerBase
    {
        private readonly ILogger<MasterRecurringScheduleController> _logger;
        private readonly IMasterRecurringScheduleService _masterRecurringScheduleService;

        public MasterRecurringScheduleController
        (
            ILogger<MasterRecurringScheduleController> logger,
            IMasterRecurringScheduleService masterRecurringScheduleService
        )
        {
            _logger = logger;
            _masterRecurringScheduleService = masterRecurringScheduleService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterRecurringSchedule(MasterRecurringScheduleDto model)
        {
            var result = await _masterRecurringScheduleService.AddMasterRecurringSchedule(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterRecurringSchedule(MasterRecurringScheduleDto model)
        {
            var result = await _masterRecurringScheduleService.UpdateMasterRecurringSchedule(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterRecurringScheduleList(PageFilterDto model)
        {
            var result = await _masterRecurringScheduleService.GetMasterRecurringScheduleList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterRecurringScheduleById(int id)
        {
            var result = await _masterRecurringScheduleService.GetMasterRecurringScheduleById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterRecurringSchedule(int id)
        {
            var result = await _masterRecurringScheduleService.DeleteMasterRecurringSchedule(id);

            return Ok(result);
        }
    }
}