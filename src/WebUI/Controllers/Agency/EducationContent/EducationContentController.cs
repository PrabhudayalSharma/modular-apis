using App.Core.Interfaces.Agency.EducationContent;
using App.Core.Models.Agency.EducationContent;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.EducationContent
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationContentController : ControllerBase
    {
        private readonly ILogger<EducationContentController> _logger;
        private readonly IEducationContentService _educationContentService;
        public EducationContentController(ILogger<EducationContentController> logger, IEducationContentService educationContentService)
        {
            _logger = logger;
            _educationContentService = educationContentService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteContent([FromBody] EducationContentRequestDto request)
        {
            var result = await _educationContentService.AddUpdateEducationContent(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllContentList([FromBody] EducationContentListRequestDto filter)
        {
            var result = await _educationContentService.GetEducationContentList(filter);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> ViewEducationContentList([FromBody] EducationContentListRequestDto filter)
        {
            var result = await _educationContentService.GetEducationContentListByLogInId(filter);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetContentbyId(int id)
        {
            var result = await _educationContentService.GetEducationContentDetailsById(id);
            return Ok(result);
        }

    }
}
