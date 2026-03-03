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
    public class MasterSpecialitysController : ControllerBase
    {
        private readonly ILogger<MasterSpecialitysController> _logger;
        private readonly IMasterSpecialitysService _masterSpecialitysService;

        public MasterSpecialitysController
        (
            ILogger<MasterSpecialitysController> logger,
            IMasterSpecialitysService masterSpecialitysService
        )
        {
            _logger = logger;
            _masterSpecialitysService = masterSpecialitysService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterSpecialitys(MasterSpecialitysDto model)
        {
            var result = await _masterSpecialitysService.AddMasterSpecialitys(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterSpecialitys(MasterSpecialitysDto model)
        {
            var result = await _masterSpecialitysService.UpdateMasterSpecialitys(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterSpecialitysList(PageFilterDto model)
        {
            var result = await _masterSpecialitysService.GetMasterSpecialitysList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterSpecialitysById(int id)
        {
            var result = await _masterSpecialitysService.GetMasterSpecialitysById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterSpecialitys(int id)
        {
            var result = await _masterSpecialitysService.DeleteMasterSpecialitys(id);

            return Ok(result);
        }
    }
}