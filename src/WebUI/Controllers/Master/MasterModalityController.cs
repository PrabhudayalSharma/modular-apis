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
    public class MasterModalityController : ControllerBase
    {
        private readonly ILogger<MasterModalityController> _logger;
        private readonly IMasterModalityService _masterModalityService;

        public MasterModalityController
        (
            ILogger<MasterModalityController> logger,
            IMasterModalityService masterModalityService
        )
        {
            _logger = logger;
            _masterModalityService = masterModalityService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterModality(MasterModalityDto model)
        {
            var result = await _masterModalityService.AddMasterModality(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterModality(MasterModalityDto model)
        {
            var result = await _masterModalityService.UpdateMasterModality(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterModalityList(PageFilterDto model)
        {
            var result = await _masterModalityService.GetMasterModalityList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterModalityById(int id)
        {
            var result = await _masterModalityService.GetMasterModalityById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterModality(int id)
        {
            var result = await _masterModalityService.DeleteMasterModality(id);

            return Ok(result);
        }
    }
}