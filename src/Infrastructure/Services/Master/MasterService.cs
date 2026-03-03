using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Dapper;
using System.Data;
using System.Threading.Tasks;


namespace Infrastructure.Services.Master
{
    [TransientService]
    public class MasterService : IMastersService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        public MasterService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResultDto<AllAppointmentType>> GetAllAppointmentTypes()
        {
            return await GetMasterData<AllAppointmentType>("AppointmentType");
        }

        public async Task<PagedResultDto<AllCardType>> GetAllCardTypes()
        {
            return await GetMasterData<AllCardType>("CardType");
        }

        public async Task<PagedResultDto<AllColors>> GetAllColors()
        {
            return await GetMasterData<AllColors>("Colors");
        }

        public async Task<PagedResultDto<Degree>> GetAllDegreeDetails()
        {
            return await GetMasterData<Degree>("Degree");
        }

        public async Task<PagedResultDto<AllDiagnosisCode>> GetAllDiagnosisCodes()
        {
            return await GetMasterData<AllDiagnosisCode>("DiagnosisCode");
        }

        public async Task<PagedResultDto<DocumentType>> GetAllDocumentTypeDetails()
        {
            return await GetMasterData<DocumentType>("DocumentType");
        }

        public async Task<PagedResultDto<AllEthinicities>> GetAllEthinicities()
        {
            return await GetMasterData<AllEthinicities>("Ethinicity");
        }

        public async Task<PagedResultDto<Genders>> GetAllGendersDetails()
        {
            return await GetMasterData<Genders>("Gender");
        }

        public async Task<PagedResultDto<ICDCodes>> GetAllICDCodes()
        {
            return await GetMasterData<ICDCodes>("ICDCode");
        }

        public async Task<PagedResultDto<Language>> GetAllLanguageDetails()
        {
            return await GetMasterData<Language>("Language");
        }

        public async Task<PagedResultDto<Location>> GetAllLocations()
        {
            return await GetMasterData<Location>("Locations");
        }

        public async Task<PagedResultDto<MaritalStatus>> GetAllMaritalStatus()
        {
            return await GetMasterData<MaritalStatus>("MaritalStatus");
        }

        public async Task<PagedResultDto<GenderExpression>> GetAllMasterGenderExpression()
        {
            return await GetMasterData<GenderExpression>("GenderExpression");
        }

        public async Task<PagedResultDto<Pronouns>> GetAllMasterPronouns()
        {
            return await GetMasterData<Pronouns>("Pronouns");
        }

        public async Task<PagedResultDto<Suffix>> GetAllMasterSuffix()
        {
            return await GetMasterData<Suffix>("Suffix");
        }

        public async Task<PagedResultDto<TimeZones>> GetAllMasterTimezones()
        {
            return await GetMasterData<TimeZones>("TimeZones");
        }

        public async Task<PagedResultDto<AllModifiers>> GetAllModifiers()
        {
            return await GetMasterData<AllModifiers>("Modifiers");
        }

        public async Task<PagedResultDto<PayRollGroup>> GetAllPayRollGroupDetails()
        {
            return await GetMasterData<PayRollGroup>("PayRollgroups");
        }

        public async Task<PagedResultDto<AllPlaceOfService>> GetAllPlaceOfService()
        {

            return await GetMasterData<AllPlaceOfService>("PlaceOfService");
        }

        public async Task<PagedResultDto<PrescribeClinicion>> GetAllPrescribeClinician()
        {

            return await GetMasterData<PrescribeClinicion>("PrescribeClinician");
        }

        public async Task<PagedResultDto<AllRaces>> GetAllRaces()
        {
            return await GetMasterData<AllRaces>("Race");
        }

        public async Task<PagedResultDto<AllRecurringSchedule>> GetAllRecurringSchedule()
        {
            return await GetMasterData<AllRecurringSchedule>("RecurringSchedule");
        }

        public async Task<PagedResultDto<ReferalSource>> GetAllReferalSource()
        {
            return await GetMasterData<ReferalSource>("ReferalSource");
        }

        public async Task<PagedResultDto<Relationship>> GetAllRelationshipDetails()
        {
            return await GetMasterData<Relationship>("Relationship");
        }

        public async Task<PagedResultDto<Roles>> GetAllRoleDetails()
        {
            return await GetMasterData<Roles>("Roles");
        }
        //Portal Role or Role Permission
        public async Task<PagedResultDto<Roles>> GetOrgRoleDetails()
        {
            return await GetMasterData<Roles>("OrgRole");
        }

        public async Task<PagedResultDto<Service>> GetAllServicesDetails()
        {

            return await GetMasterData<Service>("Services");
        }

        public async Task<PagedResultDto<Speciality>> GetAllSpecialitiesDetails()
        {

            return await GetMasterData<Speciality>("Specialitys");

        }

        public async Task<PagedResultDto<AllWeekDays>> GetAllWeekDays()
        {
            return await GetMasterData<AllWeekDays>("WeekDays");

        }
        public async Task<PagedResultDto<AllStates>> GetAllState()
        {
            return await GetMasterData<AllStates>("State");

        }

        public async Task<PagedResultDto<AllPayers>> GetAllPayers()
        {
            return await GetMasterData<AllPayers>("Payer");

        }
        public async Task<PagedResultDto<AllProcedures>> GetAllProcedures()
        {
            return await GetMasterData<AllProcedures>("Procedure");

        }

        public async Task<PagedResultDto<AllProcedures>> GetProceduresBySearch(string searchText = "")
        {
            var result = await GetMasterData<AllProcedures>("Procedure", searchText);
            return result;

        }
        public async Task<PagedResultDto<AllFaclityLocations>> GetAllFaclityLocations()
        {
            return await GetMasterData<AllFaclityLocations>("FacilityLocation");

        }
        public async Task<PagedResultDto<AllClient>> GetAllClientList()
        {
            return await GetMasterData<AllClient>("Client");

        }
        public async Task<PagedResultDto<TModel>> GetMasterData<TModel>(string type, string searchText = "")
            where TModel : class
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<TModel>
                (
                    DapperConstants.usp_admGetAllMaster,
                    new
                    {
                        type = type,
                        OrganizationId = _currentUserService.OrganizationId,
                        searchText = searchText
                    },
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<TModel>
            {
                PageNumber = 1,
                PageSize = result.Count,
                Records = result,
                TotalRecords = result.Count
            };

        }
    }
}
