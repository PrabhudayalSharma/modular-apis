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
    public class MasterLanguageController : ControllerBase
    {
        private readonly ILogger<MasterLanguageController> _logger;
        private readonly IMasterLanguageService _masterLanguageService;

        public MasterLanguageController
        (
            ILogger<MasterLanguageController> logger,
            IMasterLanguageService masterLanguageService
        )
        {
            _logger = logger;
            _masterLanguageService = masterLanguageService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterLanguage(MasterLanguageDto model)
        {
            var result = await _masterLanguageService.AddMasterLanguage(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterLanguage(MasterLanguageDto model)
        {
            var result = await _masterLanguageService.UpdateMasterLanguage(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterLanguageList(PageFilterDto model)
        {
            var result = await _masterLanguageService.GetMasterLanguageList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterLanguageById(int id)
        {
            var result = await _masterLanguageService.GetMasterLanguageById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterLanguage(int id)
        {
            var result = await _masterLanguageService.DeleteMasterLanguage(id);

            return Ok(result);
        }
    }
}