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
    public class MasterPrescribeClinicianController : ControllerBase
    {
        private readonly ILogger<MasterPrescribeClinicianController> _logger;
        private readonly IMasterPrescribeClinicianService _masterPrescribeClinicianService;

        public MasterPrescribeClinicianController
        (
            ILogger<MasterPrescribeClinicianController> logger,
            IMasterPrescribeClinicianService masterPrescribeClinicianService
        )
        {
            _logger = logger;
            _masterPrescribeClinicianService = masterPrescribeClinicianService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterPrescribeClinician(MasterPrescribeClinicianDto model)
        {
            var result = await _masterPrescribeClinicianService.AddMasterPrescribeClinician(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterPrescribeClinician(MasterPrescribeClinicianDto model)
        {
            var result = await _masterPrescribeClinicianService.UpdateMasterPrescribeClinician(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterPrescribeClinicianList(PageFilterDto model)
        {
            var result = await _masterPrescribeClinicianService.GetMasterPrescribeClinicianList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterPrescribeClinicianById(int id)
        {
            var result = await _masterPrescribeClinicianService.GetMasterPrescribeClinicianById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterPrescribeClinician(int id)
        {
            var result = await _masterPrescribeClinicianService.DeleteMasterPrescribeClinician(id);

            return Ok(result);
        }
    }
}