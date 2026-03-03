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
    public class ReviewOfSystemsFieldsController : ControllerBase
    {
        private readonly ILogger<ReviewOfSystemsFieldsController> _logger;
        private readonly IReviewOfSystemsFieldsService _reviewOfSystemsFieldsService;

        public ReviewOfSystemsFieldsController
        (
            ILogger<ReviewOfSystemsFieldsController> logger,
            IReviewOfSystemsFieldsService reviewOfSystemsFieldsService
        )
        {
            _logger = logger;
            _reviewOfSystemsFieldsService = reviewOfSystemsFieldsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddReviewOfSystemsFields(ReviewOfSystemsFieldsDto model)
        {
            var result = await _reviewOfSystemsFieldsService.AddReviewOfSystemsFields(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateReviewOfSystemsFields(ReviewOfSystemsFieldsDto model)
        {
            var result = await _reviewOfSystemsFieldsService.UpdateReviewOfSystemsFields(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetReviewOfSystemsFieldsList(PageFilterDto model)
        {
            var result = await _reviewOfSystemsFieldsService.GetReviewOfSystemsFieldsList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetReviewOfSystemsFieldsById(int id)
        {
            var result = await _reviewOfSystemsFieldsService.GetReviewOfSystemsFieldsById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteReviewOfSystemsFields(int id)
        {
            var result = await _reviewOfSystemsFieldsService.DeleteReviewOfSystemsFields(id);

            return Ok(result);
        }
    }
}