using App.Core.Interfaces.Patient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookNewAppointment : ControllerBase
    {
        private readonly ILogger<BookNewAppointment> _logger;
        private readonly IBookAppointmentService _bookAppointmentService;

        public BookNewAppointment(ILogger<BookNewAppointment> logger, IBookAppointmentService bookAppointmentService)
        {
            _logger = logger;
            _bookAppointmentService = bookAppointmentService;
        }

        [HttpGet("[action]/{orgId}")]
        public async Task<IActionResult> GetProviderListforPatient(int orgId, int providerId)
        {
            var result = await _bookAppointmentService.GetProviderListforPatient(orgId, providerId);
            return Ok(result);
        }

        [HttpGet("[action]/{aptTypeId}")]
        public async Task<IActionResult> GetAppointmentFees(int aptTypeId)
        {
            var result = await _bookAppointmentService.GetAppointmentFees(aptTypeId);
            return Ok(result);
        }

        [HttpGet("[action]/{locationId}/{AgencyMemberId}/{offset}/{startDate}")]
        public async Task<IActionResult> GetOrgMemberAvailabilityLocationById(int locationId, int AgencyMemberId, string offset, DateTime startDate)
        {
            var result = await _bookAppointmentService.GetOrgMemberAvailabilityLocationById(locationId, AgencyMemberId, offset, startDate);
            return Ok(result);
        }

        [HttpGet("[action]/{orgMemberId}/{offset}/{startDateTime}")]
        public async Task<IActionResult> CheckProviderAvailibility(int orgMemberId, string offset, DateTime startDateTime)
        {
            var result = await _bookAppointmentService.CheckProviderAvailibility(orgMemberId, offset, startDateTime);
            return Ok(result);
        }

        [HttpGet("[action]/{clientId}/{orgMemberId}")]
        public async Task<IActionResult> GetPatientLastAppointmentDetails(int clientId, int orgMemberId)
        {
            var result = await _bookAppointmentService.GetPatientLastAppointmentDetails(clientId, orgMemberId);
            return Ok(result);
        }

        [HttpGet("[action]/{orgMemberId}/{orgId}")]
        public async Task<IActionResult> GetFeesForNewVisit(int orgMemberId, int orgId)
        {
            var result = await _bookAppointmentService.GetFeesForNewVisit(orgMemberId, orgId);
            return Ok(result);
        }
    }
}
