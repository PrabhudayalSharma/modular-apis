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
    public class MasterDiagnosisCodeController : ControllerBase
    {
        private readonly ILogger<MasterDiagnosisCodeController> _logger;
        private readonly IMasterDiagnosisCodeService _masterDiagnosisCodeService;

        public MasterDiagnosisCodeController
        (
            ILogger<MasterDiagnosisCodeController> logger,
            IMasterDiagnosisCodeService masterDiagnosisCodeService
        )
        {
            _logger = logger;
            _masterDiagnosisCodeService = masterDiagnosisCodeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDiagnosisCode(MasterDiagnosisCodeDto model)
        {
            var result = await _masterDiagnosisCodeService.AddMasterDiagnosisCode(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDiagnosisCode(MasterDiagnosisCodeDto model)
        {
            var result = await _masterDiagnosisCodeService.UpdateMasterDiagnosisCode(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDiagnosisCodeList(PageFilterDto model)
        {
            var result = await _masterDiagnosisCodeService.GetMasterDiagnosisCodeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDiagnosisCodeById(int id)
        {
            var result = await _masterDiagnosisCodeService.GetMasterDiagnosisCodeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDiagnosisCode(int id)
        {
            var result = await _masterDiagnosisCodeService.DeleteMasterDiagnosisCode(id);

            return Ok(result);
        }
    }
}