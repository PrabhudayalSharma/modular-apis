using System.Collections.Generic;

namespace App.Core.Models.Master
{

    //public class RolesResponseDto
    //{
    //    public IList<Roles> Roles { get; set; }
    //}
    public class Roles
    {
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public int TypeId { get; set; }
        public string CodeKey { get; set; } = "";

    }

    //public class DegreeResponseDto
    //{
    //    public IList<Degree> Degree { get; set; }
    //}
    public class Degree
    {
        public int MasterDegreeId { get; set; }
        public string? DegreeName { get; set; }
    }

    //public class GendersResponseDto
    //{
    //    public IList<Genders> Genders { get; set; }
    //}
    public class Genders
    {
        public int GenderId { get; set; }
        public string? GenderName { get; set; }
    }

    //public class LanguageResponseDto
    //{
    //    public IList<Language> Language { get; set; }
    //}
    public class Language
    {
        public int LanguageId { get; set; }
        public string? LanguageName { get; set; }
    }

    //public class PayRollGroupResponseDto
    //{
    //    public IList<PayRollGroup> PayRollGroup { get; set; }
    //}
    public class PayRollGroup
    {
        public int PayRollGroupID { get; set; }
        public string PayRollGroupName { get; set; }
    }

    //public class DocumentTypeResponseDto
    //{
    //    public IList<DocumentType> DocumentType { get; set; }
    //}
    public class DocumentType
    {
        public int DocumentTypeID { get; set; }
        public string DocumentName { get; set; } = string.Empty;
    }

    //public class LocationResponseDto
    //{
    //    public IList<Location> Location { get; set; }
    //}
    public class Location
    {
        public int LocationID { get; set; }
        public string? LocationName { get; set; }
    }

    //public class RelationshipResponseDto
    //{
    //    public IList<Relationship> Relationship { get; set; }
    //}
    public class Relationship
    {
        public int RelationshipID { get; set; }
        public string RelationshipName { get; set; } = string.Empty;
        public int RelationshipType { get; set; }
    }

    //public class ServicesResponseDto
    //{
    //    public IList<Service> Services { get; set; }
    //}
    public class Service
    {
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
    }

    //public class SpecialityResponseDto
    //{
    //    public IList<Speciality> Speciality { get; set; }
    //}
    public class Speciality
    {
        public int SpecialityID { get; set; }
        public string? SpecialityName { get; set; }
    }

    //public class ReferalSourceResponseDto
    //{
    //    public IList<ReferalSource> ReferalSource { get; set; }
    //}
    public class ReferalSource
    {
        public int ReferalSourceID { get; set; }

        public string ReferalSourceName { get; set; } = string.Empty;
    }

    //public class PrescribeClinicionResponseDto
    //{
    //    public IList<PrescribeClinicion> PrescribeClinicion { get; set; }
    //}
    public class PrescribeClinicion
    {
        public int PrescribeClinicionID { get; set; }

        public string PrescribeClinicionName { get; set; } = string.Empty;
    }

    //public class MaritalStatusResponseDto
    //{
    //    public IList<MaritalStatus> MaritalStatus { get; set; }
    //}
    public class MaritalStatus
    {
        public int? MaritalStatusID { get; set; }
        public string MaritalStatusName { get; set; }
    }

    //public class AllRacesResponseDto
    //{
    //    public IList<AllRaces> AllRaces { get; set; }
    //}
    public class AllRaces
    {
        public int? RaceId { get; set; }
        public string RaceName { get; set; }
    }

    //public class AllEthinicitiesResponseDto
    //{
    //    public IList<AllEthinicities> AllEthinicities { get; set; }
    //}
    public class AllEthinicities
    {
        public int? EthinicityId { get; set; }
        public string EthinicityName { get; set; }
    }

    //public class AllCardTypeResponseDto
    //{
    //    public IList<AllCardType> AllCardType { get; set; }
    //}
    public class AllCardType
    {
        public int? CardTypeId { get; set; }
        public string CardTypeName { get; set; }
    }

    //public class AllAppointmentTypeResponseDto
    //{
    //    public IList<AllAppointmentType> AllAppointmentType { get; set; }
    //}
    public class AllAppointmentType
    {
        public int? AppointmentTypeId { get; set; }
        public string AppointmentTypeName { get; set; }
    }

    //public class AllColorsResponseDto
    //{
    //    public IList<AllColors> AllColors { get; set; }
    //}
    public class AllColors
    {
        public int? ColorId { get; set; }
        public string ColorCode { get; set; }
    }

    //public class AllWeekDaysResponseDto
    //{
    //    public IList<AllWeekDays> AllWeekDays { get; set; }
    //}
    public class AllWeekDays
    {
        public int? MasterWeekDaysId { get; set; }
        public string WeekDayName { get; set; }
    }
    public class AllStates
    {
        public int CountryID { get; set; }
        public int OrganizationId { get; set; }
        public int StateId { get; set; }
        public string StateName { get; set; }
        public string StateShortName { get; set; }
    }


    //public class AllDiagnosisCodeResponseDto
    //{
    //    public IList<AllDiagnosisCode> AllDiagnosisCode { get; set; }
    //}
    public class AllDiagnosisCode
    {
        public int DiagnosisCodeId { get; set; }
        public string DiagnosisCode { get; set; }
    }
    //public class AllRecurringScheduleResponseDto
    //{
    //    public IList<AllRecurringSchedule> AllRecurringSchedule { get; set; }
    //}

    public class AllRecurringSchedule
    {
        public int RecurringScheduleId { get; set; }
        public string RecurringScheduleName { get; set; }
    }

    //public class AllModifiersResponseDto
    //{
    //    public IList<AllModifiers> AllModifiers { get; set; }
    //}
    public class AllModifiers
    {
        public int? ModifierId { get; set; }
        public string ModifierName { get; set; }
    }

    public class AllModuleResponseDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int RoleId { get; set; }
        public int DisplayOrder { get; set; }
        public string ModuleIcon { get; set; }
        public string NavigationLink { get; set; }
    }
    public class ScreenPermissionResponseDto
    {
        public int ScreenId { get; set; }
        public int ModuleId { get; set; }
        public int RoleId { get; set; }
        public string ScreenName { get; set; }
        public string ScreenIcon { get; set; }
        public int DisplayOrder { get; set; }
        public string NavigationLink { get; set; }
    }
    public class ActionPermissionResponseDto
    {
        public int ActionId { get; set; }
        public int? ModuleId { get; set; }
        public int RoleId { get; set; }
        public int? ScreenId { get; set; }
        public string ActionName { get; set; }
        public int DisplayOrder { get; set; }
    }
    public class PermissionsResponseDto
    {
        public int PermissionId { get; set; }
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int? ModuleId { get; set; }
        public int? ScreenId { get; set; }
        public int? ActionId { get; set; }
        public bool Permission { get; set; }
    }
    public class AllModulesType
    {
        public List<AllModuleResponseDto> AllModule { get; set; }
        public List<ScreenPermissionResponseDto> ScreenPermission { get; set; }
        public List<ActionPermissionResponseDto> ActionPermission { get; set; }
        public List<PermissionsResponseDto> Permissions { get; set; }
    }
    public class ModuleResponseDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int RoleId { get; set; }
        public int DisplayOrder { get; set; }
        public string ModuleIcon { get; set; }
        public string NavigationLink { get; set; }
        public bool Permission { get; set; }
    }
    public class ScreenResponseDto
    {
        public int ScreenId { get; set; }
        public string ScreenName { get; set; }
        public int ModuleId { get; set; }
        public int RoleId { get; set; }
        public int DisplayOrder { get; set; }
        public string ScreenIcon { get; set; }
        public string NavigationLink { get; set; }
        public bool Permission { get; set; }
    }
    public class ActionResponseDto
    {
        public int ActionId { get; set; }
        public string ActionName { get; set; }
        public int RoleId { get; set; }
        public int DisplayOrder { get; set; }
        public bool Permission { get; set; }
        public int ScreenId { get; set; }
    }
    public class AllPermissions
    {
        public List<ModuleResponseDto> Modules { get; set; }
        public List<ScreenResponseDto> Screens { get; set; }
        public List<ActionResponseDto> Actions { get; set; }
    }

    //public class AllGenderExpressionResponseDto
    //{
    //    public IList<GenderExpression> GenderExpression { get; set; }
    //}
    public class GenderExpression
    {
        public int GenderExpressionId { get; set; }
        public string? GenderExpressionName { get; set; }
    }

    //public class AllSuffixResponseDto
    //{
    //    public IList<Suffix> Suffix { get; set; }
    //}

    public class Suffix
    {
        public int SuffixId { get; set; }
        public string? SuffixName { get; set; }
    }

    //public class AllPronounsResponseDto
    //{
    //    public IList<Pronouns> Pronouns { get; set; }
    //}

    public class Pronouns
    {
        public int PronounsId { get; set; }
        public string? PronounsName { get; set; }
    }

    //public class AllTImeZonesResponseDto
    //{
    //    public IList<TimeZones> Timezones { get; set; }
    //}
    public class TimeZones
    {
        public int MasterTimeZoneId { get; set; }
        //public int TimeZoneId { get; set; }
        public string MasterTimeZoneName { get; set; }
        //public string TimeZoneName { get; set; }
        public string MasterTimeZoneInUTC { get; set; }
    }

    //public class ICDCodeResponseDto
    //{
    //    public IList<ICDCodes> ICDCode { get; set; }
    //}

    public class ICDCodes
    {
        public int ICDCodeId { get; set; }
        public string? ICDCode { get; set; }
        public string? ICDCodeDesc { get; set; }
    }

    //public class AllPlaceOfServiceResponseDto
    //{
    //    public IList<AllPlaceOfService> AllPlaceOfService { get; set; }
    //}

    public class AllPlaceOfService
    {
        public int PlaceOfServiceId { get; set; }
        public string PlaceOfServiceName { get; set; }
        public string PlaceOfServiceCode { get; set; }
    }

    public class AllPayers
    {
        public int InsuranceCompanyId { get; set; }
        public string Name { get; set; }
        public int InsuranceType { get; set; }
    }
    public class AllProcedures
    {
        public int ProcedureAppointmentId { get; set; }
        public string ProcedureId { get; set; }
        public string CPTCode { get; set; }

        public string Description { get; set; }

        public string ServiceUnit { get; set; }
        public string Fee { get; set; }
        public string PlaceOfServiceId { get; set; }
        public string DefaultApptDurationId { get; set; }
        public string ColorAssignedId { get; set; }

        public string modifier { get; set; }
        public bool AddOnCharge { get; set; }
    }
    public class AllFaclityLocations
    {
        public int OrgFacilitySetupLocationsId { get; set; }
        public int OrgFacilitiesSetupId { get; set; }
        public int OrganizationId { get; set; }
        public string LocationName { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string TimeZone { get; set; }

    }
    public class AllClient
    {
        public int ClientId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Mrn { get; set; } = string.Empty;

    }

}
