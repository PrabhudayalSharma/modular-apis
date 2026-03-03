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
    public class MentalStatusExaminationController : ControllerBase
    {
        private readonly ILogger<MentalStatusExaminationController> _logger;
        private readonly IMentalStatusExaminationService _mentalStatusExaminationService;

        public MentalStatusExaminationController
        (
            ILogger<MentalStatusExaminationController> logger,
            IMentalStatusExaminationService mentalStatusExaminationService
        )
        {
            _logger = logger;
            _mentalStatusExaminationService = mentalStatusExaminationService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMentalStatusExamination(MentalStatusExaminationDto model)
        {
            var result = await _mentalStatusExaminationService.AddMentalStatusExamination(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMentalStatusExamination(MentalStatusExaminationDto model)
        {
            var result = await _mentalStatusExaminationService.UpdateMentalStatusExamination(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMentalStatusExaminationList(PageFilterDto model)
        {
            var result = await _mentalStatusExaminationService.GetMentalStatusExaminationList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMentalStatusExaminationById(int id)
        {
            var result = await _mentalStatusExaminationService.GetMentalStatusExaminationById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMentalStatusExamination(int id)
        {
            var result = await _mentalStatusExaminationService.DeleteMentalStatusExamination(id);

            return Ok(result);
        }
    }
}