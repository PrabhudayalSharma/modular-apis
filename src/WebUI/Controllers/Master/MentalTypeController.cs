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
    public class MentalTypeController : ControllerBase
    {
        private readonly ILogger<MentalTypeController> _logger;
        private readonly IMentalTypeService _mentalTypeService;

        public MentalTypeController
        (
            ILogger<MentalTypeController> logger,
            IMentalTypeService mentalTypeService
        )
        {
            _logger = logger;
            _mentalTypeService = mentalTypeService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMentalType(MentalTypeDto model)
        {
            var result = await _mentalTypeService.AddMentalType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMentalType(MentalTypeDto model)
        {
            var result = await _mentalTypeService.UpdateMentalType(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMentalTypeList(PageFilterDto model)
        {
            var result = await _mentalTypeService.GetMentalTypeList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMentalTypeById(int id)
        {
            var result = await _mentalTypeService.GetMentalTypeById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMentalType(int id)
        {
            var result = await _mentalTypeService.DeleteMentalType(id);

            return Ok(result);
        }
    }
}