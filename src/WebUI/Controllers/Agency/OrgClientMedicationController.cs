using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Medication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgClientMedicationController : ControllerBase
    {
        private readonly ILogger<OrgClientMedicationController> _logger;
        private readonly IOrgClientMedicationService _orgClientMedicationService;

        public OrgClientMedicationController(ILogger<OrgClientMedicationController> logger, IOrgClientMedicationService orgClientMedicationService)
        {
            _logger = logger;
            _orgClientMedicationService = orgClientMedicationService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteClientMedication([FromBody] MedicationDto medicationDto)
        {
            var result = await _orgClientMedicationService.AddUpdateDeleteClientMedication(medicationDto);
            return Ok(result);
        }
        [HttpPost("[action]/{ClientId}")]
        public async Task<IActionResult> GetAllClientMedication(PageFilterDto filter, int ClientId)
        {
            var result = await _orgClientMedicationService.GetAllClientMedication(filter, ClientId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClientMedicationById(int id)
        {
            var result = await _orgClientMedicationService.GetClientMedicationById(id);
            return Ok(result);
        }
    }
}
