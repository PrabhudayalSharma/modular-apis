using App.Core.Interfaces.Agency.Availability;
using App.Core.Models.Agency.Availabilty;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.Availability
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersAvailabilityController : ControllerBase
    {
        private readonly ILogger<MembersAvailabilityController> _logger;
        private readonly IMembersAvailabilityService _membersAvailability;
        public MembersAvailabilityController(ILogger<MembersAvailabilityController> logger, IMembersAvailabilityService membersAvailability)
        {
            _logger = logger;
            _membersAvailability = membersAvailability;
        }

        //[AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> MemberAddUpdateAvailability([FromBody] MemberAvailabilityDto filter)
        {
            var result = await _membersAvailability.MemberAddUpdateAvailability(filter);

            return Ok(result);
        }

        [HttpPost("[action]/{OrgMemberId}")]
        public async Task<IActionResult> GetMemberAvailabilityById(int OrgMemberId)
        {
            var result = await _membersAvailability.GetMemberAvailabilityById(OrgMemberId);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllMemberAvailability(AllMemberAvailabilityDto memberAvailabilityDto)
        {
            var result = await _membersAvailability.GetAllMemberAvailability(memberAvailabilityDto);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMemberAvailabilityLocationById([FromBody] DaysAvailability filter)
        {
            var result = await _membersAvailability.GetMemberAvailabilityLocationById(filter);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetMemberAvailabilityListById([FromBody] DaysAvailability filter)
        {
            var result = await _membersAvailability.GetMemberAvailabilityListById(filter);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetStaffAvailability(StaffAvailabilityInDateRangeDto request)
        {
            var result = await _membersAvailability.GetStaffAvailability(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CheckAppointmentAvailability(AppointmentAvailabilityStatusDto request)
        {
            var result = await _membersAvailability.CheckAppointmentAvailability(request);

            return Ok(result);
        }
    }
}
