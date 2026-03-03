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
    public class MasterDegreeController : ControllerBase
    {
        private readonly ILogger<MasterDegreeController> _logger;
        private readonly IMasterDegreeService _masterDegreeService;

        public MasterDegreeController
        (
            ILogger<MasterDegreeController> logger,
            IMasterDegreeService masterDegreeService
        )
        {
            _logger = logger;
            _masterDegreeService = masterDegreeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDegree(MasterDegreeDto model)
        {
            var result = await _masterDegreeService.AddMasterDegree(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDegree(MasterDegreeDto model)
        {
            var result = await _masterDegreeService.UpdateMasterDegree(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDegreeList(PageFilterDto model)
        {
            var result = await _masterDegreeService.GetMasterDegreeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDegreeById(int id)
        {
            var result = await _masterDegreeService.GetMasterDegreeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDegree(int id)
        {
            var result = await _masterDegreeService.DeleteMasterDegree(id);

            return Ok(result);
        }
    }
}