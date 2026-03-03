using App.Common.Models;
using App.Core.Interfaces.Agency.GroupAssignment;
using App.Core.Models.Agency.GroupAssignment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.GroupAssignment
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupAttendanceSettingController : ControllerBase
    {
        private readonly ILogger<GroupAttendanceSettingController> _logger;
        private readonly IGroupAttendanceSettingService _groupAttendanceService;

        public GroupAttendanceSettingController(ILogger<GroupAttendanceSettingController> logger, IGroupAttendanceSettingService groupAttendanceService)
        {
            _logger = logger;
            _groupAttendanceService = groupAttendanceService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateGroupAttendance([FromBody] AttendanceSettingRequestDto request)
        {
            var result = await _groupAttendanceService.AddUpdateGroupAttendance(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllGroupAttendance(PageFilterDto request, int groupAssesmentId)
        {
            var result = await _groupAttendanceService.GetAllGroupAttendance(request, groupAssesmentId);
            return Ok(result);
        }

        [HttpGet("[action]/{groupAttendanceSettingId}")]
        public async Task<IActionResult> GetAttendanceSettingById(int groupAttendanceSettingId)
        {
            var result = await _groupAttendanceService.GetAttendanceSettingById(groupAttendanceSettingId);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveAttendace(ActiveInactiveDto request)
        {
            var result = await _groupAttendanceService.SetActiveInactiveAttendace(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteGroupAttendance(ActiveInactiveDto request)
        {
            var result = await _groupAttendanceService.DeleteGroupAttendance(request);

            return Ok(result);
        }

        //GROUP APPOINTMENT ATTENDEES

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateGroupAppointmentAttendees(List<GroupAppointmentAttendeesDto> request)
        {
            var result = await _groupAttendanceService.AddUpdateGroupAppointmentAttendees(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetGroupAppointmentAttendees(AttendeeFilterDto request)
        {
            var result = await _groupAttendanceService.GetGroupAppointmentAttendees(request);

            return Ok(result);
        }
    }
}
