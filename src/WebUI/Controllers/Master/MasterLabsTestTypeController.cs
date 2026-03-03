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
    public class MasterLabsTestTypeController : ControllerBase
    {
        private readonly ILogger<MasterLabsTestTypeController> _logger;
        private readonly IMasterLabsTestTypeService _masterLabsTestTypeService;

        public MasterLabsTestTypeController
        (
            ILogger<MasterLabsTestTypeController> logger,
            IMasterLabsTestTypeService masterLabsTestTypeService
        )
        {
            _logger = logger;
            _masterLabsTestTypeService = masterLabsTestTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterLabsTestType(MasterLabsTestTypeDto model)
        {
            var result = await _masterLabsTestTypeService.AddMasterLabsTestType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterLabsTestType(MasterLabsTestTypeDto model)
        {
            var result = await _masterLabsTestTypeService.UpdateMasterLabsTestType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterLabsTestTypeList(PageFilterDto model)
        {
            var result = await _masterLabsTestTypeService.GetMasterLabsTestTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterLabsTestTypeById(int id)
        {
            var result = await _masterLabsTestTypeService.GetMasterLabsTestTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterLabsTestType(int id)
        {
            var result = await _masterLabsTestTypeService.DeleteMasterLabsTestType(id);

            return Ok(result);
        }
    }
}