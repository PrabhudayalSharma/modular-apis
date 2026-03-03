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
    public class MasterColorsController : ControllerBase
    {
        private readonly ILogger<MasterColorsController> _logger;
        private readonly IMasterColorsService _masterColorsService;

        public MasterColorsController
        (
            ILogger<MasterColorsController> logger,
            IMasterColorsService masterColorsService
        )
        {
            _logger = logger;
            _masterColorsService = masterColorsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterColors(MasterColorsDto model)
        {
            var result = await _masterColorsService.AddMasterColors(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterColors(MasterColorsDto model)
        {
            var result = await _masterColorsService.UpdateMasterColors(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterColorsList(PageFilterDto model)
        {
            var result = await _masterColorsService.GetMasterColorsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterColorsById(int id)
        {
            var result = await _masterColorsService.GetMasterColorsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterColors(int id)
        {
            var result = await _masterColorsService.DeleteMasterColors(id);

            return Ok(result);
        }
    }
}