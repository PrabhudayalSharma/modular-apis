using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Diagnosis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgClientDiagnosisController : ControllerBase
    {
        private readonly ILogger<OrgClientDiagnosisController> _logger;
        private readonly IOrgClientDiagnosisService _orgClientDiagnosisService;

        public OrgClientDiagnosisController(ILogger<OrgClientDiagnosisController> logger, IOrgClientDiagnosisService orgClientDiagnosisService)
        {
            _logger = logger;
            _orgClientDiagnosisService = orgClientDiagnosisService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteClientDiagnosis([FromBody] DiagnosisDto diagnosisDto)
        {
            var result = await _orgClientDiagnosisService.AddUpdateDeleteClientDiagnosis(diagnosisDto);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetStatusDiseasePlan([FromBody] StatusDiseasePlanRequest statusDiseasePlanRequest)
        {
            var result = await _orgClientDiagnosisService.SetStatusDiseasePlan(statusDiseasePlanRequest);
            return Ok(result);
        }
        [HttpPost("[action]/{ClientId}")]
        public async Task<IActionResult> GetAllClientDiagnosis(PageFilterDto filter, int ClientId)
        {
            var result = await _orgClientDiagnosisService.GetAllClientDiagnosis(filter, ClientId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClientDiagnosisById(int id)
        {
            var result = await _orgClientDiagnosisService.GetClientDiagnosisById(id);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveDiagnosis(DiagnosisActiveDto databaseActiveDto)
        {
            var result = await _orgClientDiagnosisService.SetActiveInactiveDiagnosis(databaseActiveDto);

            return Ok(result);
        }

    }
}
