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
    public class MasterModifiersController : ControllerBase
    {
        private readonly ILogger<MasterModifiersController> _logger;
        private readonly IMasterModifiersService _masterModifiersService;

        public MasterModifiersController
        (
            ILogger<MasterModifiersController> logger,
            IMasterModifiersService masterModifiersService
        )
        {
            _logger = logger;
            _masterModifiersService = masterModifiersService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterModifiers(MasterModifiersDto model)
        {
            var result = await _masterModifiersService.AddMasterModifiers(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterModifiers(MasterModifiersDto model)
        {
            var result = await _masterModifiersService.UpdateMasterModifiers(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterModifiersList(PageFilterDto model)
        {
            var result = await _masterModifiersService.GetMasterModifiersList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterModifiersById(int id)
        {
            var result = await _masterModifiersService.GetMasterModifiersById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterModifiers(int id)
        {
            var result = await _masterModifiersService.DeleteMasterModifiers(id);

            return Ok(result);
        }
    }
}