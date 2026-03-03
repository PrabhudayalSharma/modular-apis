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
    public class MasterGenderController : ControllerBase
    {
        private readonly ILogger<MasterGenderController> _logger;
        private readonly IMasterGenderService _masterGenderService;

        public MasterGenderController
        (
            ILogger<MasterGenderController> logger,
            IMasterGenderService masterGenderService
        )
        {
            _logger = logger;
            _masterGenderService = masterGenderService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterGender(MasterGenderDto model)
        {
            var result = await _masterGenderService.AddMasterGender(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterGender(MasterGenderDto model)
        {
            var result = await _masterGenderService.UpdateMasterGender(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterGenderList(PageFilterDto model)
        {
            var result = await _masterGenderService.GetMasterGenderList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterGenderById(int id)
        {
            var result = await _masterGenderService.GetMasterGenderById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterGender(int id)
        {
            var result = await _masterGenderService.DeleteMasterGender(id);

            return Ok(result);
        }
    }
}