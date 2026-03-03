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
    public class MasterEthinicityController : ControllerBase
    {
        private readonly ILogger<MasterEthinicityController> _logger;
        private readonly IMasterEthinicityService _masterEthinicityService;

        public MasterEthinicityController
        (
            ILogger<MasterEthinicityController> logger,
            IMasterEthinicityService masterEthinicityService
        )
        {
            _logger = logger;
            _masterEthinicityService = masterEthinicityService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterEthinicity(MasterEthinicityDto model)
        {
            var result = await _masterEthinicityService.AddMasterEthinicity(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterEthinicity(MasterEthinicityDto model)
        {
            var result = await _masterEthinicityService.UpdateMasterEthinicity(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterEthinicityList(PageFilterDto model)
        {
            var result = await _masterEthinicityService.GetMasterEthinicityList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterEthinicityById(int id)
        {
            var result = await _masterEthinicityService.GetMasterEthinicityById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterEthinicity(int id)
        {
            var result = await _masterEthinicityService.DeleteMasterEthinicity(id);

            return Ok(result);
        }
    }
}