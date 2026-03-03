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
    public class MasterCountriesController : ControllerBase
    {
        private readonly ILogger<MasterCountriesController> _logger;
        private readonly IMasterCountriesService _masterCountriesService;

        public MasterCountriesController
        (
            ILogger<MasterCountriesController> logger,
            IMasterCountriesService masterCountriesService
        )
        {
            _logger = logger;
            _masterCountriesService = masterCountriesService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddMasterCountries(MasterCountriesDto model)
        {
            var result = await _masterCountriesService.AddMasterCountries(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateMasterCountries(MasterCountriesDto model)
        {
            var result = await _masterCountriesService.UpdateMasterCountries(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMasterCountriesList(PageFilterDto model)
        {
            var result = await _masterCountriesService.GetMasterCountriesList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetMasterCountriesById(int id)
        {
            var result = await _masterCountriesService.GetMasterCountriesById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteMasterCountries(int id)
        {
            var result = await _masterCountriesService.DeleteMasterCountries(id);

            return Ok(result);
        }
    }
}