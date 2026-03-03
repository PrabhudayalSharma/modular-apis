using App.Core.Interfaces.Agency;
using App.Core.Models.Agency;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuleScreenActionController : ControllerBase
    {
        private readonly ILogger<ModuleScreenActionController> _logger;
        private readonly IModuleScreenActionService _moduleScreenAction;
        public ModuleScreenActionController(ILogger<ModuleScreenActionController> logger, IModuleScreenActionService moduleScreenAction)
        {
            _logger = logger;
            _moduleScreenAction = moduleScreenAction;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetModuleScreenActionList([FromBody] ModuleScreenActionRequestDto filter)
        {
            var result = await _moduleScreenAction.GetModuleScreenActionList(filter);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdatePermission(PermissionsRequestDto request)
        {
            var result = await _moduleScreenAction.AddUpdatePermission(request);
            return Ok(result);
        }
    }
}
