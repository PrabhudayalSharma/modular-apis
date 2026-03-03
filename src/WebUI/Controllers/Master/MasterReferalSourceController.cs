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
    public class MasterReferalSourceController : ControllerBase
    {
        private readonly ILogger<MasterReferalSourceController> _logger;
        private readonly IMasterReferalSourceService _masterReferalSourceService;

        public MasterReferalSourceController
        (
            ILogger<MasterReferalSourceController> logger,
            IMasterReferalSourceService masterReferalSourceService
        )
        {
            _logger = logger;
            _masterReferalSourceService = masterReferalSourceService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterReferalSource(MasterReferalSourceDto model)
        {
            var result = await _masterReferalSourceService.AddMasterReferalSource(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterReferalSource(MasterReferalSourceDto model)
        {
            var result = await _masterReferalSourceService.UpdateMasterReferalSource(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterReferalSourceList(PageFilterDto model)
        {
            var result = await _masterReferalSourceService.GetMasterReferalSourceList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterReferalSourceById(int id)
        {
            var result = await _masterReferalSourceService.GetMasterReferalSourceById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterReferalSource(int id)
        {
            var result = await _masterReferalSourceService.DeleteMasterReferalSource(id);

            return Ok(result);
        }
    }
}