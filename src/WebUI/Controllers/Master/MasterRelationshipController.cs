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
    public class MasterRelationshipController : ControllerBase
    {
        private readonly ILogger<MasterRelationshipController> _logger;
        private readonly IMasterRelationshipService _masterRelationshipService;

        public MasterRelationshipController
        (
            ILogger<MasterRelationshipController> logger,
            IMasterRelationshipService masterRelationshipService
        )
        {
            _logger = logger;
            _masterRelationshipService = masterRelationshipService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterRelationship(MasterRelationshipDto model)
        {
            var result = await _masterRelationshipService.AddMasterRelationship(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterRelationship(MasterRelationshipDto model)
        {
            var result = await _masterRelationshipService.UpdateMasterRelationship(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterRelationshipList(PageFilterDto model)
        {
            var result = await _masterRelationshipService.GetMasterRelationshipList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterRelationshipById(int id)
        {
            var result = await _masterRelationshipService.GetMasterRelationshipById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterRelationship(int id)
        {
            var result = await _masterRelationshipService.DeleteMasterRelationship(id);

            return Ok(result);
        }
    }
}