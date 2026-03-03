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
    public class MasterWeekDaysController : ControllerBase
    {
        private readonly ILogger<MasterWeekDaysController> _logger;
        private readonly IMasterWeekDaysService _masterWeekDaysService;

        public MasterWeekDaysController
        (
            ILogger<MasterWeekDaysController> logger,
            IMasterWeekDaysService masterWeekDaysService
        )
        {
            _logger = logger;
            _masterWeekDaysService = masterWeekDaysService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterWeekDays(MasterWeekDaysDto model)
        {
            var result = await _masterWeekDaysService.AddMasterWeekDays(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterWeekDays(MasterWeekDaysDto model)
        {
            var result = await _masterWeekDaysService.UpdateMasterWeekDays(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterWeekDaysList(PageFilterDto model)
        {
            var result = await _masterWeekDaysService.GetMasterWeekDaysList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterWeekDaysById(int id)
        {
            var result = await _masterWeekDaysService.GetMasterWeekDaysById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterWeekDays(int id)
        {
            var result = await _masterWeekDaysService.DeleteMasterWeekDays(id);

            return Ok(result);
        }
    }
}