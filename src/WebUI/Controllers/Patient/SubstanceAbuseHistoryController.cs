using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.SubtanceAbuseHistory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubstanceAbuseHistoryController : ControllerBase
    {
        private readonly ILogger<SubstanceAbuseHistoryController> _logger;
        private readonly ISubstanceAbuseHistoryService _substanceAbuseHistoryService;

        public SubstanceAbuseHistoryController(ILogger<SubstanceAbuseHistoryController> logger, ISubstanceAbuseHistoryService substanceAbuseHistoryService)
        {
            _logger = logger;
            _substanceAbuseHistoryService = substanceAbuseHistoryService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateSubtanceAbuseHistory([FromBody] SubtanceAbuseHistoryResponseDto request)
        {
            var result = await _substanceAbuseHistoryService.AddUpdateSubtanceAbuseHistory(request);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetSubtanceAbuseHistoryById(int id)
        {
            var result = await _substanceAbuseHistoryService.GetSubtanceAbuseHistoryById(id);
            return Ok(result);
        }
    }
}
