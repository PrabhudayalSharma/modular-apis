using App.Common.Models;
using App.Core.Models.Master;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Master
{
    public interface IMastersService
    {
        Task<PagedResultDto<Roles>> GetOrgRoleDetails();
        Task<PagedResultDto<Roles>> GetAllRoleDetails();
        Task<PagedResultDto<Degree>> GetAllDegreeDetails();
        Task<PagedResultDto<Genders>> GetAllGendersDetails();
        Task<PagedResultDto<DocumentType>> GetAllDocumentTypeDetails();
        Task<PagedResultDto<Language>> GetAllLanguageDetails();
        Task<PagedResultDto<PayRollGroup>> GetAllPayRollGroupDetails();
        Task<PagedResultDto<Speciality>> GetAllSpecialitiesDetails();
        Task<PagedResultDto<Service>> GetAllServicesDetails();
        Task<PagedResultDto<Relationship>> GetAllRelationshipDetails();
        Task<PagedResultDto<ReferalSource>> GetAllReferalSource();
        Task<PagedResultDto<PrescribeClinicion>> GetAllPrescribeClinician();
        Task<PagedResultDto<MaritalStatus>> GetAllMaritalStatus();
        Task<PagedResultDto<AllRaces>> GetAllRaces();
        Task<PagedResultDto<AllEthinicities>> GetAllEthinicities();
        Task<PagedResultDto<AllCardType>> GetAllCardTypes();
        Task<PagedResultDto<AllAppointmentType>> GetAllAppointmentTypes();
        Task<PagedResultDto<AllWeekDays>> GetAllWeekDays();
        Task<PagedResultDto<AllColors>> GetAllColors();
        Task<PagedResultDto<Location>> GetAllLocations();
        Task<PagedResultDto<AllDiagnosisCode>> GetAllDiagnosisCodes();
        Task<PagedResultDto<AllModifiers>> GetAllModifiers();
        Task<PagedResultDto<AllRecurringSchedule>> GetAllRecurringSchedule();
        Task<PagedResultDto<Suffix>> GetAllMasterSuffix();
        Task<PagedResultDto<GenderExpression>> GetAllMasterGenderExpression();
        Task<PagedResultDto<Pronouns>> GetAllMasterPronouns();
        Task<PagedResultDto<TimeZones>> GetAllMasterTimezones();
        Task<PagedResultDto<ICDCodes>> GetAllICDCodes();
        Task<PagedResultDto<AllPlaceOfService>> GetAllPlaceOfService();
        Task<PagedResultDto<AllStates>> GetAllState();
        Task<PagedResultDto<AllPayers>> GetAllPayers();
        Task<PagedResultDto<AllProcedures>> GetAllProcedures();

        Task<PagedResultDto<AllProcedures>> GetProceduresBySearch(string searchText = "");
        Task<PagedResultDto<AllFaclityLocations>> GetAllFaclityLocations();
        Task<PagedResultDto<AllClient>> GetAllClientList();


    }
}
