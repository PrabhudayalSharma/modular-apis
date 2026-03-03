using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.MedicalHistory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalHistoryController : ControllerBase
    {
        private readonly ILogger<MedicalHistoryController> _logger;
        private readonly IMedicalHistoryService _medicalHistoryService;

        public MedicalHistoryController(ILogger<MedicalHistoryController> logger, IMedicalHistoryService medicalHistoryService)
        {
            _logger = logger;
            _medicalHistoryService = medicalHistoryService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateMedicalHistory([FromBody] MedicalHistoryDto request)
        {
            var result = await _medicalHistoryService.AddUpdateMedicalHistory(request);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMedicalHistoryById(int id)
        {
            var result = await _medicalHistoryService.GetMedicalHistoryById(id);
            return Ok(result);
        }

    }
}
