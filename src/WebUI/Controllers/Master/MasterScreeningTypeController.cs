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
    public class MasterScreeningTypeController : ControllerBase
    {
        private readonly ILogger<MasterScreeningTypeController> _logger;
        private readonly IMasterScreeningTypeService _masterScreeningTypeService;

        public MasterScreeningTypeController
        (
            ILogger<MasterScreeningTypeController> logger,
            IMasterScreeningTypeService masterScreeningTypeService
        )
        {
            _logger = logger;
            _masterScreeningTypeService = masterScreeningTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterScreeningType(MasterScreeningTypeDto model)
        {
            var result = await _masterScreeningTypeService.AddMasterScreeningType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterScreeningType(MasterScreeningTypeDto model)
        {
            var result = await _masterScreeningTypeService.UpdateMasterScreeningType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterScreeningTypeList(PageFilterDto model)
        {
            var result = await _masterScreeningTypeService.GetMasterScreeningTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterScreeningTypeById(int id)
        {
            var result = await _masterScreeningTypeService.GetMasterScreeningTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterScreeningType(int id)
        {
            var result = await _masterScreeningTypeService.DeleteMasterScreeningType(id);

            return Ok(result);
        }
    }
}