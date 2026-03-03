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
    public class MasterPsychotherapyController : ControllerBase
    {
        private readonly ILogger<MasterPsychotherapyController> _logger;
        private readonly IMasterPsychotherapyService _masterPsychotherapyService;

        public MasterPsychotherapyController
        (
            ILogger<MasterPsychotherapyController> logger,
            IMasterPsychotherapyService masterPsychotherapyService
        )
        {
            _logger = logger;
            _masterPsychotherapyService = masterPsychotherapyService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterPsychotherapy(MasterPsychotherapyDto model)
        {
            var result = await _masterPsychotherapyService.AddMasterPsychotherapy(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterPsychotherapy(MasterPsychotherapyDto model)
        {
            var result = await _masterPsychotherapyService.UpdateMasterPsychotherapy(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterPsychotherapyList(PageFilterDto model)
        {
            var result = await _masterPsychotherapyService.GetMasterPsychotherapyList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterPsychotherapyById(int id)
        {
            var result = await _masterPsychotherapyService.GetMasterPsychotherapyById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterPsychotherapy(int id)
        {
            var result = await _masterPsychotherapyService.DeleteMasterPsychotherapy(id);

            return Ok(result);
        }
    }
}