using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.FamilyPsychiatricHistory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamilyPsychiatricHistoryController : ControllerBase
    {
        private readonly ILogger<FamilyPsychiatricHistoryController> _logger;
        private readonly IFamilyPsychiatricHistoryService _familyPsychiatricHistoryService;

        public FamilyPsychiatricHistoryController(ILogger<FamilyPsychiatricHistoryController> logger, IFamilyPsychiatricHistoryService familyPsychiatricHistoryService)
        {
            _logger = logger;
            _familyPsychiatricHistoryService = familyPsychiatricHistoryService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateFamilyPsychiatricHistory([FromBody] FamilyPsychiatricHistoryDto request)
        {
            var result = await _familyPsychiatricHistoryService.AddUpdateFamilyPsychiatricHistory(request);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetFamilyPsychiatricHistoryById(int id)
        {
            var result = await _familyPsychiatricHistoryService.GetFamilyPsychiatricHistoryById(id);
            return Ok(result);
        }
    }
}
