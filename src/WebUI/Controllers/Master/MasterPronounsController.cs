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
    public class MasterPronounsController : ControllerBase
    {
        private readonly ILogger<MasterPronounsController> _logger;
        private readonly IMasterPronounsService _masterPronounsService;

        public MasterPronounsController
        (
            ILogger<MasterPronounsController> logger,
            IMasterPronounsService masterPronounsService
        )
        {
            _logger = logger;
            _masterPronounsService = masterPronounsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterPronouns(MasterPronounsDto model)
        {
            var result = await _masterPronounsService.AddMasterPronouns(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterPronouns(MasterPronounsDto model)
        {
            var result = await _masterPronounsService.UpdateMasterPronouns(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterPronounsList(PageFilterDto model)
        {
            var result = await _masterPronounsService.GetMasterPronounsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterPronounsById(int id)
        {
            var result = await _masterPronounsService.GetMasterPronounsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterPronouns(int id)
        {
            var result = await _masterPronounsService.DeleteMasterPronouns(id);

            return Ok(result);
        }
    }
}