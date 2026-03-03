using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Allergy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgClientAllergyController : ControllerBase
    {
        private readonly ILogger<OrgClientAllergyController> _logger;
        private readonly IOrgClientAllergyService _orgClientAllergyService;

        public OrgClientAllergyController(ILogger<OrgClientAllergyController> logger, IOrgClientAllergyService orgClientAllergyService)
        {
            _logger = logger;
            _orgClientAllergyService = orgClientAllergyService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteClientAllergy([FromBody] AllergyDto allergyDto)
        {
            var result = await _orgClientAllergyService.AddUpdateDeleteClientAllergy(allergyDto);
            return Ok(result);
        }
        [HttpPost("[action]/{ClientId}")]
        public async Task<IActionResult> GetAllClientAllergy(PageFilterDto filter, int ClientId)
        {
            var result = await _orgClientAllergyService.GetAllClientAllergy(filter, ClientId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClientAllergyById(int id)
        {
            var result = await _orgClientAllergyService.GetClientAllergyById(id);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveAllergy(AllergyActiveDto allergyActiveDto)
        {
            var result = await _orgClientAllergyService.SetActiveInactiveAllergy(allergyActiveDto);
            return Ok(result);
        }

    }
}
