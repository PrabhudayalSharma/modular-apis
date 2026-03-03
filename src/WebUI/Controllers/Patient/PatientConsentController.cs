using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.Consents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PatientConsentController : ControllerBase
    {
        private readonly ILogger<PatientConsentController> _logger;
        private readonly IPatientConsentService _patientConsentService;

        public PatientConsentController(ILogger<PatientConsentController> logger, IPatientConsentService patientConsentService)
        {
            _logger = logger;
            _patientConsentService = patientConsentService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddPatientConsents([FromBody] PatientConsentDto request)
        {
            var result = await _patientConsentService.AddPatientConsents(request);

            return Ok(result);
        }
        [HttpGet("[action]/{clientId}")]
        public async Task<IActionResult> GetConsentPatientDetails(int clientId)
        {
            var result = await _patientConsentService.GetConsentPatientDetails(clientId);

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllConsentStatus(int clientId)
        {
            var result = await _patientConsentService.GetAllConsentStatus(clientId);

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetConsentById(int clientId, int formTypeId)
        {
            var result = await _patientConsentService.GetConsentById(clientId, formTypeId);

            return Ok(result);
        }
    }
}
