using App.Core.Interfaces.Agency.Appointment;
using App.Core.Models.Agency.Appointment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.Appointment
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {

        private readonly ILogger<AppointmentController> _logger;
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(ILogger<AppointmentController> logger, IAppointmentService appointmentService)
        {
            _logger = logger;
            _appointmentService = appointmentService;
        }
        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientAppointment([FromBody] ClientAppointmentDto request)
        {
            var result = await _appointmentService.AddUpdateClientAppointment(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetOrgClientAppointmentList([FromBody] ClientAppointmentRequestDto request)
        {
            var result = await _appointmentService.GetAllClientAppointmentDetails(request);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrgClientAppointmentbyId(int id)
        {
            var result = await _appointmentService.GetClientByAppointmentId(id);
            return Ok(result);
        }

        [HttpGet("[action]/{providerId}/{clientId}/{searchText}/")]
        public async Task<IActionResult> GetOrgClientListForProvider(int? providerId = 0, int? clientId = 0, string searchText = "")
        {
            var result = await _appointmentService.GetClientList(providerId, clientId, searchText);

            return Ok(result);
        }

        [HttpGet("[action]/{providerId}/{clientId}/{searchText}/")]
        public async Task<IActionResult> FilterOrgClientListForProvider(int? providerId = 0, int? clientId = 0, string searchText = "")
        {
            var result = await _appointmentService.FilterClientList(providerId, clientId, searchText);

            return Ok(result);
        }

        [HttpGet("[action]/{searchText}/")]
        public async Task<IActionResult> GetOrgMemberList(string searchText = "")
        {
            var result = await _appointmentService.GetMemberList(searchText);

            return Ok(result);
        }


        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetProgressNoteByAppointmentId(int id)
        {
            var result = await _appointmentService.GetProgressNoteByAppointmentId(id);
            return Ok(result);
        }

        [HttpGet("[action]/{progressNoteId}/{screen}")]
        public async Task<IActionResult> ResetProgressNote(int progressNoteId, string screen)
        {
            var result = await _appointmentService.EnablePrgressNote(progressNoteId, screen);
            return Ok(result);
        }

        [HttpGet("[action]/{appointmentId}")]
        public async Task<IActionResult> SetIsPrimeToBill(int appointmentId)
        {
            var result = await _appointmentService.PrimeToBillAppointment(appointmentId);
            return Ok(result);
        }

        [HttpGet("[action]/{clientId}")]
        public async Task<IActionResult> Get24HourPendingAppointment(int clientId)
        {
            var result = await _appointmentService.Get24HourPendingAppointment(clientId);
            return Ok(result);
        }




        [HttpPost("[action]")]
        public async Task<IActionResult> CheckInClientAppointment([FromBody] CheckInClientAppointmentRequest checkInClientAppointmentRequest)
        {
            var result = await _appointmentService.CheckInClientAppointment(checkInClientAppointmentRequest);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> RemoveAppointment([FromBody] RemoveAppointmentRequest request)
        {
            var result = await _appointmentService.DeleteAgencyClientAppointment(request);
            return Ok(result);
        }



        [HttpGet("[action]")]
        public async Task<IActionResult> GetListByLoginForAppointment()
        {
            var result = await _appointmentService.GetListByLoginForAppointment();

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAppointmentRecords([FromBody] RequestAppointmentRecord request)
        {
            var result = await _appointmentService.GetAppointmentRecords(request);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> CheckStaffAvailability([FromBody] StaffAvailabilityCheckRequest request)
        {
            var result = await _appointmentService.CheckStaffAvailability(request);
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetGroupList()
        {
            var result = await _appointmentService.GetGroupList();

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetGroupMemberList([FromBody] FilterProviderDto request)
        {
            var result = await _appointmentService.GetMemberList(request.text, request.value);

            return Ok(result);
        }
    }
}
