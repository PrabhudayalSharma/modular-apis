using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Assessments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class OrgClientAssessmentController : ControllerBase
    {
        private readonly ILogger<OrgClientAssessmentController> _logger;
        private readonly IOrgClientAssessmentService _orgClientAssessmentService;

        public OrgClientAssessmentController(ILogger<OrgClientAssessmentController> logger, IOrgClientAssessmentService orgClientAssessmentService)
        {
            _logger = logger;
            _orgClientAssessmentService = orgClientAssessmentService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteAssessment([FromBody] AssessmentDto assessmentDto)
        {
            var result = await _orgClientAssessmentService.AddUpdateDeleteAssessment(assessmentDto);
            return Ok(result);
        }
    }
}
