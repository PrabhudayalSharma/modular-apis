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
    public class MasterPayRollgroupsController : ControllerBase
    {
        private readonly ILogger<MasterPayRollgroupsController> _logger;
        private readonly IMasterPayRollgroupsService _masterPayRollgroupsService;

        public MasterPayRollgroupsController
        (
            ILogger<MasterPayRollgroupsController> logger,
            IMasterPayRollgroupsService masterPayRollgroupsService
        )
        {
            _logger = logger;
            _masterPayRollgroupsService = masterPayRollgroupsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterPayRollgroups(MasterPayRollgroupsDto model)
        {
            var result = await _masterPayRollgroupsService.AddMasterPayRollgroups(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterPayRollgroups(MasterPayRollgroupsDto model)
        {
            var result = await _masterPayRollgroupsService.UpdateMasterPayRollgroups(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterPayRollgroupsList(PageFilterDto model)
        {
            var result = await _masterPayRollgroupsService.GetMasterPayRollgroupsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterPayRollgroupsById(int id)
        {
            var result = await _masterPayRollgroupsService.GetMasterPayRollgroupsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterPayRollgroups(int id)
        {
            var result = await _masterPayRollgroupsService.DeleteMasterPayRollgroups(id);

            return Ok(result);
        }
    }
}