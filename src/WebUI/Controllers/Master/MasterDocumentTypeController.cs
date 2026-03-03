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
    public class MasterDocumentTypeController : ControllerBase
    {
        private readonly ILogger<MasterDocumentTypeController> _logger;
        private readonly IMasterDocumentTypeService _masterDocumentTypeService;

        public MasterDocumentTypeController
        (
            ILogger<MasterDocumentTypeController> logger,
            IMasterDocumentTypeService masterDocumentTypeService
        )
        {
            _logger = logger;
            _masterDocumentTypeService = masterDocumentTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterDocumentType(MasterDocumentTypeDto model)
        {
            var result = await _masterDocumentTypeService.AddMasterDocumentType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterDocumentType(MasterDocumentTypeDto model)
        {
            var result = await _masterDocumentTypeService.UpdateMasterDocumentType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterDocumentTypeList(PageFilterDto model)
        {
            var result = await _masterDocumentTypeService.GetMasterDocumentTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterDocumentTypeById(int id)
        {
            var result = await _masterDocumentTypeService.GetMasterDocumentTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterDocumentType(int id)
        {
            var result = await _masterDocumentTypeService.DeleteMasterDocumentType(id);

            return Ok(result);
        }
    }
}