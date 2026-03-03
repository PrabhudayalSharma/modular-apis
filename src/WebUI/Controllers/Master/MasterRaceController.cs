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
    public class MasterRaceController : ControllerBase
    {
        private readonly ILogger<MasterRaceController> _logger;
        private readonly IMasterRaceService _masterRaceService;

        public MasterRaceController
        (
            ILogger<MasterRaceController> logger,
            IMasterRaceService masterRaceService
        )
        {
            _logger = logger;
            _masterRaceService = masterRaceService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterRace(MasterRaceDto model)
        {
            var result = await _masterRaceService.AddMasterRace(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterRace(MasterRaceDto model)
        {
            var result = await _masterRaceService.UpdateMasterRace(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterRaceList(PageFilterDto model)
        {
            var result = await _masterRaceService.GetMasterRaceList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterRaceById(int id)
        {
            var result = await _masterRaceService.GetMasterRaceById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterRace(int id)
        {
            var result = await _masterRaceService.DeleteMasterRace(id);

            return Ok(result);
        }
    }
}