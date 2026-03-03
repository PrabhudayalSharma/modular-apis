using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.SocialHistory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialHistoryController : ControllerBase
    {
        private readonly ILogger<SocialHistoryController> _logger;
        private readonly ISocialHistoryService _socialHistoryService;

        public SocialHistoryController(ILogger<SocialHistoryController> logger, ISocialHistoryService socialHistoryService)
        {
            _logger = logger;
            _socialHistoryService = socialHistoryService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateSocialHistory([FromBody] SocialHistoryDto request)
        {
            var result = await _socialHistoryService.AddUpdateSocialHistory(request);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetSocialHistoryById(int id)
        {
            var result = await _socialHistoryService.GetSocialHistoryById(id);
            return Ok(result);
        }
    }
}
