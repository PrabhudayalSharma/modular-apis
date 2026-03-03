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
    public class InterventionFieldsController : ControllerBase
    {
        private readonly ILogger<InterventionFieldsController> _logger;
        private readonly IInterventionFieldsService _interventionFieldsService;

        public InterventionFieldsController
        (
            ILogger<InterventionFieldsController> logger,
            IInterventionFieldsService interventionFieldsService
        )
        {
            _logger = logger;
            _interventionFieldsService = interventionFieldsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddInterventionFields(InterventionFieldsDto model)
        {
            var result = await _interventionFieldsService.AddInterventionFields(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateInterventionFields(InterventionFieldsDto model)
        {
            var result = await _interventionFieldsService.UpdateInterventionFields(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetInterventionFieldsList(PageFilterDto model)
        {
            var result = await _interventionFieldsService.GetInterventionFieldsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetInterventionFieldsById(int id)
        {
            var result = await _interventionFieldsService.GetInterventionFieldsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteInterventionFields(int id)
        {
            var result = await _interventionFieldsService.DeleteInterventionFields(id);

            return Ok(result);
        }
    }
}