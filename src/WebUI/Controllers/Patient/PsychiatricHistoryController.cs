using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.PsychiatricHistory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class PsychiatricHistoryController : ControllerBase
    {
        private readonly ILogger<PsychiatricHistoryController> _logger;
        private readonly IPsychiatricHistoryService _psychiatricHistoryService;

        public PsychiatricHistoryController(ILogger<PsychiatricHistoryController> logger, IPsychiatricHistoryService psychiatricHistoryService)
        {
            _logger = logger;
            _psychiatricHistoryService = psychiatricHistoryService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdatePsychiatricHistory([FromBody] AddUpdatePsychiatricHistoryDto request)
        {
            var result = await _psychiatricHistoryService.AddUpdatePsychiatricHistory(request);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetPsychiatricHistoryById(int id)
        {
            var result = await _psychiatricHistoryService.GetPsychiatricHistoryById(id);

            return Ok(result);
        }

    }
}
