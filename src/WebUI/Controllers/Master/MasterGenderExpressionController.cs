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
    public class MasterGenderExpressionController : ControllerBase
    {
        private readonly ILogger<MasterGenderExpressionController> _logger;
        private readonly IMasterGenderExpressionService _masterGenderExpressionService;

        public MasterGenderExpressionController
        (
            ILogger<MasterGenderExpressionController> logger,
            IMasterGenderExpressionService masterGenderExpressionService
        )
        {
            _logger = logger;
            _masterGenderExpressionService = masterGenderExpressionService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterGenderExpression(MasterGenderExpressionDto model)
        {
            var result = await _masterGenderExpressionService.AddMasterGenderExpression(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterGenderExpression(MasterGenderExpressionDto model)
        {
            var result = await _masterGenderExpressionService.UpdateMasterGenderExpression(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterGenderExpressionList(PageFilterDto model)
        {
            var result = await _masterGenderExpressionService.GetMasterGenderExpressionList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterGenderExpressionById(int id)
        {
            var result = await _masterGenderExpressionService.GetMasterGenderExpressionById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterGenderExpression(int id)
        {
            var result = await _masterGenderExpressionService.DeleteMasterGenderExpression(id);

            return Ok(result);
        }
    }
}