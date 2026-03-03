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
    public class MasterLocationsController : ControllerBase
    {
        private readonly ILogger<MasterLocationsController> _logger;
        private readonly IMasterLocationsService _masterLocationsService;

        public MasterLocationsController
        (
            ILogger<MasterLocationsController> logger,
            IMasterLocationsService masterLocationsService
        )
        {
            _logger = logger;
            _masterLocationsService = masterLocationsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterLocations(MasterLocationsDto model)
        {
            var result = await _masterLocationsService.AddMasterLocations(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterLocations(MasterLocationsDto model)
        {
            var result = await _masterLocationsService.UpdateMasterLocations(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterLocationsList(PageFilterDto model)
        {
            var result = await _masterLocationsService.GetMasterLocationsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterLocationsById(int id)
        {
            var result = await _masterLocationsService.GetMasterLocationsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterLocations(int id)
        {
            var result = await _masterLocationsService.DeleteMasterLocations(id);

            return Ok(result);
        }
    }
}