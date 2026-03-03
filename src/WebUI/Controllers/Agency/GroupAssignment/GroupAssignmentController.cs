using App.Core.Interfaces.Agency.GroupAssignment;
using App.Core.Models.Agency.GroupAssignment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.GroupAssignment
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class GroupAssignmentController : ControllerBase
    {
        private readonly ILogger<GroupAssignmentController> _logger;
        private readonly IGroupAssignmentService _groupAssignmentService;

        public GroupAssignmentController(ILogger<GroupAssignmentController> logger, IGroupAssignmentService groupAssignmentService)
        {
            _logger = logger;
            _groupAssignmentService = groupAssignmentService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateGroupAssignment([FromBody] GroupAssignmentRequestDto request)
        {
            var result = await _groupAssignmentService.AddUpdateGroupAssignment(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllGroupAssignment(GroupAssignmentFilterDto request)
        {
            var result = await _groupAssignmentService.GetAllGroupAssignment(request);

            return Ok(result);
        }

        [HttpGet("[action]/{Id}")]
        public async Task<IActionResult> GetGroupAssignmmentById(int Id)
        {
            var result = await _groupAssignmentService.GetGroupAssignmmentById(Id);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ActiveInactiveGroupAssignmment(GroupAssignmentActiveDto request)
        {
            var result = await _groupAssignmentService.ActiveInactiveGroupAssignmment(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteGroupAssignmment(GroupAssignmentActiveDto request)
        {
            var result = await _groupAssignmentService.DeleteGroupAssignmment(request);

            return Ok(result);
        }

        //Enrollment        
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateEnrollement(EnrollmentRequestDto request)
        {
            var result = await _groupAssignmentService.AddUpdateEnrollement(request);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteEnrollment(EnrollmentActiveDto enrollmentActiveDto)
        {
            var result = await _groupAssignmentService.DeleteEnrollment(enrollmentActiveDto);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllEnrollement(EnrollmentFilterDto enrollmentFilterDto)
        {
            var result = await _groupAssignmentService.GetAllEnrollement(enrollmentFilterDto);

            return Ok(result);
        }
    }
}
