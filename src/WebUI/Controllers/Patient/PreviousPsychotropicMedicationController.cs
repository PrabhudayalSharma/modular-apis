using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.PreviousPsychotropicMedication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreviousPsychotropicMedicationController : ControllerBase
    {
        private readonly ILogger<PreviousPsychotropicMedicationController> _logger;
        private readonly IPreviousPsychotropicMedicationService _previousPsychotropicMedicationService;

        public PreviousPsychotropicMedicationController(ILogger<PreviousPsychotropicMedicationController> logger, IPreviousPsychotropicMedicationService previousPsychotropicMedicationService)
        {
            _logger = logger;
            _previousPsychotropicMedicationService = previousPsychotropicMedicationService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdatePreviousPsychotropicMedication([FromBody] PreviousPsychotropicMedicationDto request)
        {
            var result = await _previousPsychotropicMedicationService.AddUpdatePreviousPsychotropicMedication(request);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetPreviousPsychotropicMedicationById(int id)
        {
            var result = await _previousPsychotropicMedicationService.GetPreviousPsychotropicMedicationById(id);
            return Ok(result);
        }
    }
}
