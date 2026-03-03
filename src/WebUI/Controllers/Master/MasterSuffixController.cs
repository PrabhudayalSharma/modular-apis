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
    public class MasterSuffixController : ControllerBase
    {
        private readonly ILogger<MasterSuffixController> _logger;
        private readonly IMasterSuffixService _masterSuffixService;

        public MasterSuffixController
        (
            ILogger<MasterSuffixController> logger,
            IMasterSuffixService masterSuffixService
        )
        {
            _logger = logger;
            _masterSuffixService = masterSuffixService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterSuffix(MasterSuffixDto model)
        {
            var result = await _masterSuffixService.AddMasterSuffix(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterSuffix(MasterSuffixDto model)
        {
            var result = await _masterSuffixService.UpdateMasterSuffix(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterSuffixList(PageFilterDto model)
        {
            var result = await _masterSuffixService.GetMasterSuffixList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterSuffixById(int id)
        {
            var result = await _masterSuffixService.GetMasterSuffixById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterSuffix(int id)
        {
            var result = await _masterSuffixService.DeleteMasterSuffix(id);

            return Ok(result);
        }
    }
}