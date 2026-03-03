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
    public class MasterServicesController : ControllerBase
    {
        private readonly ILogger<MasterServicesController> _logger;
        private readonly IMasterServicesService _masterServicesService;

        public MasterServicesController
        (
            ILogger<MasterServicesController> logger,
            IMasterServicesService masterServicesService
        )
        {
            _logger = logger;
            _masterServicesService = masterServicesService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterServices(MasterServicesDto model)
        {
            var result = await _masterServicesService.AddMasterServices(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterServices(MasterServicesDto model)
        {
            var result = await _masterServicesService.UpdateMasterServices(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterServicesList(PageFilterDto model)
        {
            var result = await _masterServicesService.GetMasterServicesList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterServicesById(int id)
        {
            var result = await _masterServicesService.GetMasterServicesById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterServices(int id)
        {
            var result = await _masterServicesService.DeleteMasterServices(id);

            return Ok(result);
        }
    }
}