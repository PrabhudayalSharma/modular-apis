using App.Core.Interfaces.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : Controller
    {
        private readonly ILogger<MasterController> _logger;
        private readonly IMastersService _mastersService;
        public MasterController(ILogger<MasterController> logger, IMastersService mastersService)
        {
            _logger = logger;
            _mastersService = mastersService;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAlldegreeName()
        {
            var result = await _mastersService.GetAllDegreeDetails();

            return Ok(result);

        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllGetRoles()
        {
            var result = await _mastersService.GetAllRoleDetails();

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllDocumentType()
        {
            var result = await _mastersService.GetAllDocumentTypeDetails();
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllGenders()
        {
            var result = await _mastersService.GetAllGendersDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllLanguage()
        {
            var result = await _mastersService.GetAllLanguageDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllPayRollGroup()
        {
            var result = await _mastersService.GetAllPayRollGroupDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllServices()
        {
            var result = await _mastersService.GetAllServicesDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllSpeciality()
        {
            var result = await _mastersService.GetAllSpecialitiesDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllRelationShip()
        {
            var result = await _mastersService.GetAllRelationshipDetails();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllReferalSource()
        {
            var result = await _mastersService.GetAllReferalSource();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllPrescribingClinicians()
        {
            var result = await _mastersService.GetAllPrescribeClinician();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllMaritalStatus()
        {
            var result = await _mastersService.GetAllMaritalStatus();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllRaces()
        {
            var result = await _mastersService.GetAllRaces();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllEthinicities()
        {
            var result = await _mastersService.GetAllEthinicities();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllTypeOfCard()
        {
            var result = await _mastersService.GetAllCardTypes();
            return Ok(result);
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllAppointmentType()
        {
            var result = await _mastersService.GetAllAppointmentTypes();

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllWeekDays()
        {
            var result = await _mastersService.GetAllWeekDays();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllColors()
        {
            var result = await _mastersService.GetAllColors();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllLocations()
        {
            var result = await _mastersService.GetAllLocations();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllModifiers()
        {
            var result = await _mastersService.GetAllModifiers();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllDiagnosis()
        {
            var result = await _mastersService.GetAllDiagnosisCodes();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllRecurringSchedule()
        {
            var result = await _mastersService.GetAllRecurringSchedule();
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllMasterGenderExpression()
        {
            var result = await _mastersService.GetAllMasterGenderExpression();
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllMasterSuffix()
        {
            var result = await _mastersService.GetAllMasterSuffix();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllMasterPronouns()
        {
            var result = await _mastersService.GetAllMasterPronouns();
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllTimeZones()
        {
            var result = await _mastersService.GetAllMasterTimezones();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllICDCode()
        {
            var result = await _mastersService.GetAllICDCodes();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllPlaceOfService()
        {
            var result = await _mastersService.GetAllPlaceOfService();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetOrgRoleDetails()
        {
            var result = await _mastersService.GetOrgRoleDetails();
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllState()
        {
            var result = await _mastersService.GetAllState();
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllPayers()
        {
            var result = await _mastersService.GetAllPayers();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllProcedures()
        {
            var result = await _mastersService.GetAllProcedures();
            return Ok(result);
        }

        [HttpGet("[action]/{searchText}/")]
        public async Task<IActionResult> GetProceduresBySearch(string searchText = "")
        {
            if (searchText == "0")
            {
                var result = await _mastersService.GetAllProcedures();
                return Ok(result);
            }
            else
            {
                var result = await _mastersService.GetProceduresBySearch(searchText);
                return Ok(result);
            }


        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllFaclityLocations()
        {
            var result = await _mastersService.GetAllFaclityLocations();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllClientList()
        {
            var result = await _mastersService.GetAllClientList();
            return Ok(result);
        }
    }
}
