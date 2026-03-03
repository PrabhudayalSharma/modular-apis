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
    public class MasterIllnessAndSymptomsController : ControllerBase
    {
        private readonly ILogger<MasterIllnessAndSymptomsController> _logger;
        private readonly IMasterIllnessAndSymptomsService _masterIllnessAndSymptomsService;

        public MasterIllnessAndSymptomsController
        (
            ILogger<MasterIllnessAndSymptomsController> logger,
            IMasterIllnessAndSymptomsService masterIllnessAndSymptomsService
        )
        {
            _logger = logger;
            _masterIllnessAndSymptomsService = masterIllnessAndSymptomsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterIllnessAndSymptoms(MasterIllnessAndSymptomsDto model)
        {
            var result = await _masterIllnessAndSymptomsService.AddMasterIllnessAndSymptoms(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterIllnessAndSymptoms(MasterIllnessAndSymptomsDto model)
        {
            var result = await _masterIllnessAndSymptomsService.UpdateMasterIllnessAndSymptoms(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterIllnessAndSymptomsList(PageFilterDto model)
        {
            var result = await _masterIllnessAndSymptomsService.GetMasterIllnessAndSymptomsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterIllnessAndSymptomsById(int id)
        {
            var result = await _masterIllnessAndSymptomsService.GetMasterIllnessAndSymptomsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterIllnessAndSymptoms(int id)
        {
            var result = await _masterIllnessAndSymptomsService.DeleteMasterIllnessAndSymptoms(id);

            return Ok(result);
        }
    }
}