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
    public class MasterCardTypeController : ControllerBase
    {
        private readonly ILogger<MasterCardTypeController> _logger;
        private readonly IMasterCardTypeService _masterCardTypeService;

        public MasterCardTypeController
        (
            ILogger<MasterCardTypeController> logger,
            IMasterCardTypeService masterCardTypeService
        )
        {
            _logger = logger;
            _masterCardTypeService = masterCardTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterCardType(MasterCardTypeDto model)
        {
            var result = await _masterCardTypeService.AddMasterCardType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterCardType(MasterCardTypeDto model)
        {
            var result = await _masterCardTypeService.UpdateMasterCardType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterCardTypeList(PageFilterDto model)
        {
            var result = await _masterCardTypeService.GetMasterCardTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterCardTypeById(int id)
        {
            var result = await _masterCardTypeService.GetMasterCardTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterCardType(int id)
        {
            var result = await _masterCardTypeService.DeleteMasterCardType(id);

            return Ok(result);
        }
    }
}