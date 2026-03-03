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
    public class ExaminationTypeController : ControllerBase
    {
        private readonly ILogger<ExaminationTypeController> _logger;
        private readonly IExaminationTypeService _examinationTypeService;

        public ExaminationTypeController
        (
            ILogger<ExaminationTypeController> logger,
            IExaminationTypeService examinationTypeService
        )
        {
            _logger = logger;
            _examinationTypeService = examinationTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddExaminationType(ExaminationTypeDto model)
        {
            var result = await _examinationTypeService.AddExaminationType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateExaminationType(ExaminationTypeDto model)
        {
            var result = await _examinationTypeService.UpdateExaminationType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetExaminationTypeList(PageFilterDto model)
        {
            var result = await _examinationTypeService.GetExaminationTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetExaminationTypeById(int id)
        {
            var result = await _examinationTypeService.GetExaminationTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteExaminationType(int id)
        {
            var result = await _examinationTypeService.DeleteExaminationType(id);

            return Ok(result);
        }
    }
}