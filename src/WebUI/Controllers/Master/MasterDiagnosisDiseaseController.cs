using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterDiagnosisDiseaseController : ControllerBase
    {
        private readonly ILogger<MasterDiagnosisDiseaseController> _logger;
        private readonly IMasterDiagnosisDiseaseService _masterDiagnosisDiseaseService;

        public MasterDiagnosisDiseaseController
        (
            ILogger<MasterDiagnosisDiseaseController> logger,
            IMasterDiagnosisDiseaseService masterDiagnosisDiseaseService
        )
        {
            _logger = logger;
            _masterDiagnosisDiseaseService = masterDiagnosisDiseaseService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDiagnosisDisease(MasterDiagnosisDiseaseDto model)
        {
            var result = await _masterDiagnosisDiseaseService.AddMasterDiagnosisDisease(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDiagnosisDisease(MasterDiagnosisDiseaseDto model)
        {
            var result = await _masterDiagnosisDiseaseService.UpdateMasterDiagnosisDisease(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDiagnosisDiseaseList(PageFilterDto model)
        {
            var result = await _masterDiagnosisDiseaseService.GetMasterDiagnosisDiseaseList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDiagnosisDiseaseById(int id)
        {
            var result = await _masterDiagnosisDiseaseService.GetMasterDiagnosisDiseaseById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDiagnosisDisease(int id)
        {
            var result = await _masterDiagnosisDiseaseService.DeleteMasterDiagnosisDisease(id);

            return Ok(result);
        }
    }
}