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
    public class MasterAppointmentTypeController : ControllerBase
    {
        private readonly ILogger<MasterAppointmentTypeController> _logger;
        private readonly IMasterAppointmentTypeService _masterAppointmentTypeService;

        public MasterAppointmentTypeController
        (
            ILogger<MasterAppointmentTypeController> logger,
            IMasterAppointmentTypeService masterAppointmentTypeService
        )
        {
            _logger = logger;
            _masterAppointmentTypeService = masterAppointmentTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterAppointmentType(MasterAppointmentTypeDto model)
        {
            var result = await _masterAppointmentTypeService.AddMasterAppointmentType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterAppointmentType(MasterAppointmentTypeDto model)
        {
            var result = await _masterAppointmentTypeService.UpdateMasterAppointmentType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterAppointmentTypeList(PageFilterDto model)
        {
            var result = await _masterAppointmentTypeService.GetMasterAppointmentTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterAppointmentTypeById(int id)
        {
            var result = await _masterAppointmentTypeService.GetMasterAppointmentTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterAppointmentType(int id)
        {
            var result = await _masterAppointmentTypeService.DeleteMasterAppointmentType(id);

            return Ok(result);
        }
    }
}