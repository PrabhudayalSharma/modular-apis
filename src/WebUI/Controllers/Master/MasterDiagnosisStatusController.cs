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
    public class MasterDiagnosisStatusController : ControllerBase
    {
        private readonly ILogger<MasterDiagnosisStatusController> _logger;
        private readonly IMasterDiagnosisStatusService _masterDiagnosisStatusService;

        public MasterDiagnosisStatusController
        (
            ILogger<MasterDiagnosisStatusController> logger,
            IMasterDiagnosisStatusService masterDiagnosisStatusService
        )
        {
            _logger = logger;
            _masterDiagnosisStatusService = masterDiagnosisStatusService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDiagnosisStatus(MasterDiagnosisStatusDto model)
        {
            var result = await _masterDiagnosisStatusService.AddMasterDiagnosisStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDiagnosisStatus(MasterDiagnosisStatusDto model)
        {
            var result = await _masterDiagnosisStatusService.UpdateMasterDiagnosisStatus(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDiagnosisStatusList(PageFilterDto model)
        {
            var result = await _masterDiagnosisStatusService.GetMasterDiagnosisStatusList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDiagnosisStatusById(int id)
        {
            var result = await _masterDiagnosisStatusService.GetMasterDiagnosisStatusById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDiagnosisStatus(int id)
        {
            var result = await _masterDiagnosisStatusService.DeleteMasterDiagnosisStatus(id);

            return Ok(result);
        }
    }
}