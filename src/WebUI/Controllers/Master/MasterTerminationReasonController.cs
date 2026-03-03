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
    public class MasterTerminationReasonController : ControllerBase
    {
        private readonly ILogger<MasterTerminationReasonController> _logger;
        private readonly IMasterTerminationReasonService _masterTerminationReasonService;

        public MasterTerminationReasonController
        (
            ILogger<MasterTerminationReasonController> logger,
            IMasterTerminationReasonService masterTerminationReasonService
        )
        {
            _logger = logger;
            _masterTerminationReasonService = masterTerminationReasonService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterTerminationReason(MasterTerminationReasonDto model)
        {
            var result = await _masterTerminationReasonService.AddMasterTerminationReason(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterTerminationReason(MasterTerminationReasonDto model)
        {
            var result = await _masterTerminationReasonService.UpdateMasterTerminationReason(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterTerminationReasonList(PageFilterDto model)
        {
            var result = await _masterTerminationReasonService.GetMasterTerminationReasonList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterTerminationReasonById(int id)
        {
            var result = await _masterTerminationReasonService.GetMasterTerminationReasonById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterTerminationReason(int id)
        {
            var result = await _masterTerminationReasonService.DeleteMasterTerminationReason(id);

            return Ok(result);
        }
    }
}