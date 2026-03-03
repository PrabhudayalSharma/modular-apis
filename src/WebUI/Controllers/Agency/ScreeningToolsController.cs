using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.ScreeningTools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreeningToolsController : ControllerBase
    {
        private readonly ILogger<ScreeningToolsController> _logger;
        private readonly IScreeningToolService _screeningToolService;

        public ScreeningToolsController(ILogger<ScreeningToolsController> logger, IScreeningToolService screeningToolService)
        {
            _logger = logger;
            _screeningToolService = screeningToolService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AssignScreeningTool([FromBody] ScreeningToolDto screeningToolDto)
        {
            var result = await _screeningToolService.AssignScreeningTool(screeningToolDto);
            return Ok(result);
        }
        [HttpGet("[action]/{TypeId}")]
        public async Task<IActionResult> GetQuestionByTypeId(int TypeId)
        {
            var result = await _screeningToolService.GetQuestionByTypeId(TypeId);
            return Ok(result);
        }
        [HttpGet("[action]/{ClientId}")]
        public async Task<IActionResult> GetAssignedScreeningtoolByTypeId(int ClientId)
        {
            var result = await _screeningToolService.GetAssignedScreeningtoolByTypeId(ClientId);
            return Ok(result);
        }
        [HttpGet("[action]/{ScreeningToolId}")]
        public async Task<IActionResult> GetScreeningtoolById(int ScreeningToolId)
        {
            var result = await _screeningToolService.GetScreeningtoolById(ScreeningToolId);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateScreeningAnswer([FromBody] ScreeningAnswerDto screeningAnswerDto)
        {
            var result = await _screeningToolService.AddUpdateScreeningAnswer(screeningAnswerDto);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetCompletedScreeningtoolByTypeId([FromBody] ScreeningToolFlterDto filter)
        {
            var result = await _screeningToolService.GetCompletedScreeningtoolByTypeId(filter);
            return Ok(result);
        }
    }
}
