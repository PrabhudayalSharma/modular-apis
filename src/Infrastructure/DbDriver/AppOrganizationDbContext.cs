using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Helpers;
using App.Core.Models.Common;
using Dapper;
using Domain.Entities.Claim;
using Domain.Entities.Common;
using Domain.Entities.Communication;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Domain.Entities.Organization.GroupAssignment;
using Domain.Entities.Patient;
using Domain.Entities.Payer;
using Domain.Entities.Progress;
using Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Infrastructure.DbDriver
{
    internal sealed class AppOrganizationDbContext : AppBaseDbContext, IAppOrganizationDbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public AppOrganizationDbContext(DbContextOptions<AppOrganizationDbContext> dbContextOptions, ICurrentUserService currentUserService)
            : base(dbContextOptions, currentUserService)
        {
            _currentUserService = currentUserService;
        }

        #region Entities
        public DbSet<AddonPaymentInfo> AddonPaymentInfos { get; set; }
        public DbSet<ADHDOrPsychostimulants> ADHDOrPsychostimulants { get; set; }
        public DbSet<AdjustmentsForClaim> AdjustmentsForClaims { get; set; }
        public DbSet<AppointmentTypeInfo> AppointmentTypeInfos { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AttendeeDetails> AttendeeDetails { get; set; }
        public DbSet<AuditLogColumn> AuditLogColumns { get; set; }
        public DbSet<AuditlogInfo> AuditlogInfos { get; set; }
        public DbSet<AuditLogs> AuditLogs { get; set; }
        public DbSet<AuditLogTable> AuditLogTables { get; set; }
        public DbSet<BatchClaims> BatchClaims { get; set; }
        public DbSet<Benefits> Benefits { get; set; }
        public DbSet<CalendarTrackRecords> CalendarTrackRecords { get; set; }
        public DbSet<CalenderSelectedProviders> CalenderSelectedProviders { get; set; }
        public DbSet<CardInfo> CardInfos { get; set; }
        public DbSet<ChargeInfo> ChargeInfos { get; set; }
        public DbSet<ChatConnectedUser> ChatConnectedUsers { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatRoomMessage> ChatRoomMessages { get; set; }
        public DbSet<ChatRoomUser> ChatRoomUsers { get; set; }
        public DbSet<ClaimInsuranceInfo> ClaimInsuranceInfos { get; set; }
        public DbSet<ClaimResponse> ClaimResponses { get; set; }
        public DbSet<ClaimResponseMessage> ClaimResponseMessages { get; set; }
        public DbSet<Claims> Claims { get; set; }
        public DbSet<ClaimServiceLine> ClaimServiceLines { get; set; }
        public DbSet<ClaimServiceLinePaymentDetails> ClaimServiceLinePaymentDetails { get; set; }
        public DbSet<ClaimSubmittedServiceLines> ClaimSubmittedServiceLines { get; set; }
        public DbSet<ClaimUploadResponse> ClaimUploadResponses { get; set; }
        public DbSet<ClearingHouse> ClearingHouses { get; set; }
        public DbSet<ClientAddressContactInfo> ClientAddressContactInfos { get; set; }
        public DbSet<ClientAddressContactInfoLog> ClientAddressContactInfoLogs { get; set; }
        public DbSet<ClientAppointmentHistory> ClientAppointmentHistorys { get; set; }
        public DbSet<ClientAppointments> ClientAppointments { get; set; }
        public DbSet<ClientCardInfo> ClientCardInfos { get; set; }
        public DbSet<ClientContactInfo> ClientContactInfos { get; set; }
        public DbSet<ClientContactInfoLog> ClientContactInfoLogs { get; set; }
        public DbSet<ClientCreditCardInfo> ClientCreditCardInfos { get; set; }
        public DbSet<ClientDocuments> ClientDocuments { get; set; }
        public DbSet<ClientInfo> ClientInfos { get; set; }
        public DbSet<ClientInfoLog> ClientInfoLogs { get; set; }
        public DbSet<ClientInsuranceAndSubscriberInfo> ClientInsuranceAndSubscriberInfos { get; set; }
        public DbSet<ClientInsuranceAndSubscriberInfoLog> ClientInsuranceAndSubscriberInfoLogs { get; set; }
        public DbSet<ClientMailingAddress> ClientMailingAddress { get; set; }
        public DbSet<ClientMailingAddressLog> ClientMailingAddressLogs { get; set; }
        public DbSet<ClientRequest> ClientRequests { get; set; }
        public DbSet<ClientTreatmentDocument> ClientTreatmentDocuments { get; set; }
        public DbSet<ClientTreatmentDocumentDetails> ClientTreatmentDocumentDetails { get; set; }
        public DbSet<CognitiveEnhancers> CognitiveEnhancers { get; set; }
        public DbSet<CommonAntidepressants> CommonAntidepressants { get; set; }
        public DbSet<Consents> Consents { get; set; }
        public DbSet<CustomerInfo> CustomerInfos { get; set; }
        public DbSet<DevelopmentalHistory> DevelopmentalHistorys { get; set; }
        public DbSet<DischargeNote> DischargeNotes { get; set; }
        public DbSet<EducationalWorkHistory> EducationalWorkHistorys { get; set; }
        public DbSet<EligibilityCheck> EligibilityChecks { get; set; }
        public DbSet<EmergencyContactNotification> EmergencyContactNotifications { get; set; }
        public DbSet<ERAAdjustments> ERAAdjustments { get; set; }
        public DbSet<ERACharge> ERACharges { get; set; }
        public DbSet<ERAClaim> ERAClaims { get; set; }
        public DbSet<ERAResponse> ERAResponses { get; set; }
        public DbSet<ExaminationType> ExaminationTypes { get; set; }
        public DbSet<FamilyPsychiatricHistory> FamilyPsychiatricHistorys { get; set; }
        public DbSet<FieldSetup> FieldSetups { get; set; }
        public DbSet<FormSections> FormSections { get; set; }
        public DbSet<GroupSessionInvitations> GroupSessionInvitations { get; set; }
        public DbSet<GroupSessionRecordings> GroupSessionRecordings { get; set; }
        public DbSet<GroupSessions> GroupSessions { get; set; }
        public DbSet<GroupSessionTokens> GroupSessionTokens { get; set; }
        public DbSet<GuardianDetailLogs> GuardianDetailLogs { get; set; }
        public DbSet<GuardianDetails> GuardianDetails { get; set; }
        public DbSet<HistoryOfAbuse> HistoryOfAbuses { get; set; }
        public DbSet<HistoryOfPresentIllness> HistoryOfPresentIllness { get; set; }
        public DbSet<InsuranceCompanies> InsuranceCompanies { get; set; }
        public DbSet<InsuredPersonDetails> InsuredPersonDetails { get; set; }
        public DbSet<InterventionFields> InterventionFields { get; set; }
        public DbSet<Interventions> Interventions { get; set; }
        public DbSet<Labs> Labs { get; set; }
        public DbSet<LateCancellation> LateCancellations { get; set; }
        public DbSet<LessCommonAntidepressants> LessCommonAntidepressants { get; set; }
        public DbSet<LoginInfo> LoginInfos { get; set; }
        public DbSet<Macro> Macros { get; set; }
        public DbSet<MasterActionPermission> MasterActionPermissions { get; set; }
        public DbSet<MasterAdjustmentGroupCode> MasterAdjustmentGroupCodes { get; set; }
        public DbSet<MasterAppointmentType> MasterAppointmentTypes { get; set; }
        public DbSet<MasterCardType> MasterCardTypes { get; set; }
        public DbSet<MasterCity> MasterCitys { get; set; }
        public DbSet<MasterClaimStatus> MasterClaimStatus { get; set; }
        public DbSet<MasterColors> MasterColors { get; set; }
        public DbSet<MasterCountries> MasterCountries { get; set; }
        public DbSet<MasterDegree> MasterDegrees { get; set; }
        public DbSet<MasterDiagnosisCode> MasterDiagnosisCodes { get; set; }
        public DbSet<MasterDiagnosisDisease> MasterDiagnosisDiseases { get; set; }
        public DbSet<MasterDiagnosisPlan> MasterDiagnosisPlans { get; set; }
        public DbSet<MasterDiagnosisStatus> MasterDiagnosisStatus { get; set; }
        public DbSet<MasterDocumentType> MasterDocumentTypes { get; set; }
        public DbSet<MasterEthinicity> MasterEthinicitys { get; set; }
        public DbSet<MasterGender> MasterGenders { get; set; }
        public DbSet<MasterGenderExpression> MasterGenderExpressions { get; set; }
        public DbSet<MasterICDCode> MasterICDCodes { get; set; }
        public DbSet<MasterIllnessAndSymptoms> MasterIllnessAndSymptoms { get; set; }
        public DbSet<MasterLabsTestType> MasterLabsTestTypes { get; set; }
        public DbSet<MasterLanguage> MasterLanguages { get; set; }
        public DbSet<MasterLateCancellationPlan> MasterLateCancellationPlans { get; set; }
        public DbSet<MasterLocations> MasterLocations { get; set; }
        public DbSet<MasterMaritalStatus> MasterMaritalStatus { get; set; }
        public DbSet<MasterModality> MasterModalitys { get; set; }
        public DbSet<MasterModifiers> MasterModifiers { get; set; }
        public DbSet<MasterModuleType> MasterModuleTypes { get; set; }
        public DbSet<MasterPaymentTypes> MasterPaymentTypes { get; set; }
        public DbSet<MasterPayRollgroups> MasterPayRollgroups { get; set; }
        public DbSet<MasterPlaceOfService> MasterPlaceOfServices { get; set; }
        public DbSet<MasterPrescribeClinician> MasterPrescribeClinicians { get; set; }
        public DbSet<MasterPronouns> MasterPronouns { get; set; }
        public DbSet<MasterPsychotherapy> MasterPsychotherapys { get; set; }
        public DbSet<MasterRace> MasterRaces { get; set; }
        public DbSet<MasterRecurringSchedule> MasterRecurringSchedules { get; set; }
        public DbSet<MasterReferalSource> MasterReferalSources { get; set; }
        public DbSet<MasterRelationship> MasterRelationships { get; set; }
        public DbSet<MasterRoles> MasterRoles { get; set; }
        public DbSet<MasterScreeningToolQuestions> MasterScreeningToolQuestions { get; set; }
        public DbSet<MasterScreeningType> MasterScreeningTypes { get; set; }
        public DbSet<MasterScreenPermission> MasterScreenPermissions { get; set; }
        public DbSet<MasterServices> MasterServices { get; set; }
        public DbSet<MasterSpecialitys> MasterSpecialitys { get; set; }
        public DbSet<MasterState> MasterStates { get; set; }
        public DbSet<MasterSuffix> MasterSuffixs { get; set; }
        public DbSet<MasterTerminationReason> MasterTerminationReasons { get; set; }
        public DbSet<MasterTimeZone> MasterTimeZones { get; set; }
        public DbSet<MasterWeekDays> MasterWeekDays { get; set; }
        public DbSet<MedicalHistory> MedicalHistorys { get; set; }
        public DbSet<MedicationOrAssistedTreatments> MedicationOrAssistedTreatments { get; set; }
        public DbSet<MeetingDetails> MeetingDetails { get; set; }
        public DbSet<MentalExamination> MentalExaminations { get; set; }
        public DbSet<MentalStatusExamination> MentalStatusExaminations { get; set; }
        public DbSet<MentalType> MentalTypes { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageDocuments> MessageDocuments { get; set; }
        public DbSet<MessageRecepient> MessageRecepients { get; set; }
        public DbSet<MiscellaneousNote> MiscellaneousNotes { get; set; }
        public DbSet<MoodStabilizersAntipsychotics> MoodStabilizersAntipsychotics { get; set; }
        public DbSet<MoodStabilizersOrAnticonvulsants> MoodStabilizersOrAnticonvulsants { get; set; }
        public DbSet<NotesForClaim> NotesForClaims { get; set; }
        public DbSet<OrgFacilitiesSetupInfo> OrgFacilitiesSetupInfos { get; set; }
        public DbSet<OrgFacilitySetupLocations> OrgFacilitySetupLocations { get; set; }
        public DbSet<OrgFacilitySetupPayToAddress> OrgFacilitySetupPayToAddress { get; set; }
        public DbSet<OrgMemberAvailability> OrgMemberAvailabilitys { get; set; }
        public DbSet<OrgMemberContactInfo> OrgMemberContactInfos { get; set; }
        public DbSet<OrgMemberContactInfoLocation> OrgMemberContactInfoLocations { get; set; }
        public DbSet<OrgMemberEducationAndCred> OrgMemberEducationAndCreds { get; set; }
        public DbSet<OrgMemberInfo> OrgMemberInfos { get; set; }
        public DbSet<OrgMembersDetails> OrgMembersDetails { get; set; }
        public DbSet<OrgMembersDocuments> OrgMembersDocuments { get; set; }
        public DbSet<OrgMembersServices> OrgMembersServices { get; set; }
        public DbSet<OrgMembersSpeciality> OrgMembersSpecialitys { get; set; }
        public DbSet<OrgMemberUser> OrgMemberUsers { get; set; }
        public DbSet<OrgThirdPartyConfiguration> OrgThirdPartyConfigurations { get; set; }
        public DbSet<Others> Others { get; set; }
        public DbSet<OtherSocialHistory> OtherSocialHistorys { get; set; }
        public DbSet<OtherSubstancesAbuseHistory> OtherSubstancesAbuseHistorys { get; set; }
        public DbSet<ParentScreenChildMapping> ParentScreenChildMappings { get; set; }
        public DbSet<PatientEncounter> PatientEncounters { get; set; }
        public DbSet<PaymentDetails> PaymentDetails { get; set; }
        public DbSet<PaymentInfo> PaymentInfos { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<PracticeAssignment> PracticeAssignments { get; set; }
        public DbSet<PreviousPsychotropicMedicationMaster> PreviousPsychotropicMedicationMasters { get; set; }
        public DbSet<Procedure> Procedures { get; set; }
        public DbSet<ProgressNoteAddendum> ProgressNoteAddendums { get; set; }
        public DbSet<ProgressNoteAllergy> ProgressNoteAllergys { get; set; }
        public DbSet<ProgressNoteDiagnosis> ProgressNoteDiagnosis { get; set; }
        public DbSet<ProgressNoteMedication> ProgressNoteMedications { get; set; }
        public DbSet<ProgressNotes> ProgressNotes { get; set; }
        public DbSet<ProgressNotesLog> ProgressNotesLogs { get; set; }
        public DbSet<PsychiatricEvaluationTable> PsychiatricEvaluationTables { get; set; }
        public DbSet<PsychiatricHistory> PsychiatricHistorys { get; set; }
        public DbSet<PsychiatricProgressNote> PsychiatricProgressNotes { get; set; }
        public DbSet<Psychotherapy> Psychotherapys { get; set; }
        public DbSet<RecordingDetails> RecordingDetails { get; set; }
        public DbSet<RecurringAppointment> RecurringAppointments { get; set; }
        public DbSet<ReferralSource> ReferralSources { get; set; }
        public DbSet<RelationShipHistory> RelationShipHistorys { get; set; }
        public DbSet<ReleaseOfInformationInfo> ReleaseOfInformationInfos { get; set; }
        public DbSet<ReviewOfSystems> ReviewOfSystems { get; set; }
        public DbSet<ReviewOfSystemsFields> ReviewOfSystemsFields { get; set; }
        public DbSet<ReviewOfSystemsSection> ReviewOfSystemsSections { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<ScreeningToolAnswers> ScreeningToolAnswers { get; set; }
        public DbSet<ScreeningToolInfo> ScreeningToolInfos { get; set; }
        public DbSet<Sedatives> Sedatives { get; set; }
        public DbSet<SitePreference> SitePreferences { get; set; }
        public DbSet<SubmittedClaimInsuranceInfo> SubmittedClaimInsuranceInfos { get; set; }
        public DbSet<SubmittedClaims> SubmittedClaims { get; set; }
        public DbSet<SubstanceAbuseHistory> SubstanceAbuseHistorys { get; set; }
        public DbSet<SuicideAndPrevention> SuicideAndPreventions { get; set; }
        public DbSet<SuicidePreventionFields> SuicidePreventionFields { get; set; }
        public DbSet<SuicidePreventionSection> SuicidePreventionSections { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<SupportTicketActivity> SupportTicketActivitys { get; set; }
        public DbSet<SupportTicketCommentDocument> SupportTicketCommentDocuments { get; set; }
        public DbSet<SupportTicketComments> SupportTicketComments { get; set; }
        public DbSet<SupportTicketContactPersonDetails> SupportTicketContactPersonDetails { get; set; }
        public DbSet<SupportTicketDocument> SupportTicketDocuments { get; set; }
        public DbSet<TelephoneEncounterNote> TelephoneEncounterNotes { get; set; }
        public DbSet<TherapyIntakeNotes> TherapyIntakeNotes { get; set; }
        public DbSet<TherapyProgressNotes> TherapyProgressNotes { get; set; }
        public DbSet<TranquilizersOrAntiAnxietyAgents> TranquilizersOrAntiAnxietyAgents { get; set; }
        public DbSet<TreatmentFocus> TreatmentFocus { get; set; }
        public DbSet<TreatmentGoal> TreatmentGoals { get; set; }
        public DbSet<TreatmentPlan> TreatmentPlans { get; set; }
        public DbSet<UpdateHistory> UpdateHistorys { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserPasswordHistory> UserPasswordHistorys { get; set; }
        public DbSet<EducationContentRole> EducationContentRole { get; set; }
        public DbSet<EducationContentCategory> EducationContentCategory { get; set; }
        public DbSet<EducationContents> EducationContents { get; set; }
        public DbSet<OrgGroupAssignment> OrgGroupAssignment { get; set; }
        public DbSet<OrgPatientGroupEnrollment> OrgPatientGroupEnrollment { get; set; }
        public DbSet<OrgGroupAttendanceSetting> OrgGroupAttendanceSetting { get; set; }
        public DbSet<OrgGroupRecordAttendance> OrgGroupRecordAttendance { get; set; }

        #endregion

        #region Implementing abstract class
        public override void PerformPostSaveAuditLog(List<PropertyDifferenceDto> properties)
        {
            var data = XmlSerializerHelper.GetXmlString(properties);

            using var connection = new SqlConnection(Database.GetConnectionString());
            string lastSegment = "";
            if (!String.IsNullOrEmpty(_currentUserService.ScreenName))
            {
                //Uri uri = new Uri(_currentUserService.ScreenName);

                //string[] segments = uri.Segments;
                string[] segments = _currentUserService.ScreenName.Split("/");

                lastSegment = segments.Length > 2 ? segments[2].TrimEnd('/') : segments[segments.Length - 1].TrimEnd('/');
            }


            var dbParams = new
            {
                user_id = _currentUserService.UserId,
                ip_address = _currentUserService.IpAddress,
                screen_name = lastSegment,
                xml_data = data
            };

            var result = connection.QueryFirstOrDefault<AppResponse>
            (
                DapperConstants.usp_admPerformAuditLog,
                dbParams,
                commandType: CommandType.StoredProcedure
            );
        }

        public override void ConfigureHasQueryFilter(ModelBuilder builder)
        {
            builder.Entity<AddonPaymentInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ADHDOrPsychostimulants>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AdjustmentsForClaim>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AppointmentTypeInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Assessment>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AttendeeDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditLogColumn>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditlogInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditLogs>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<AuditLogTable>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<BatchClaims>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Benefits>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CalendarTrackRecords>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CalenderSelectedProviders>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CardInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ChargeInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ChatConnectedUser>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ChatRoom>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ChatRoomMessage>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ChatRoomUser>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimInsuranceInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimResponse>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimResponseMessage>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Claims>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimServiceLine>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimServiceLinePaymentDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimSubmittedServiceLines>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClaimUploadResponse>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClearingHouse>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientAddressContactInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientAddressContactInfoLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientAppointmentHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientAppointments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientCardInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientContactInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientContactInfoLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientCreditCardInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientDocuments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientInfoLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientInsuranceAndSubscriberInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientInsuranceAndSubscriberInfoLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientMailingAddress>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientMailingAddressLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientRequest>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientTreatmentDocument>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ClientTreatmentDocumentDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CognitiveEnhancers>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CommonAntidepressants>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Consents>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<CustomerInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<DevelopmentalHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<DischargeNote>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<EducationalWorkHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<EligibilityCheck>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<EmergencyContactNotification>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ERAAdjustments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ERACharge>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ERAClaim>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ERAResponse>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ExaminationType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<FamilyPsychiatricHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<FieldSetup>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<FormSections>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GroupSessionInvitations>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GroupSessionRecordings>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GroupSessions>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GroupSessionTokens>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GuardianDetailLogs>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<GuardianDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<HistoryOfAbuse>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<HistoryOfPresentIllness>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<InsuranceCompanies>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<InsuredPersonDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<InterventionFields>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Interventions>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Labs>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<LateCancellation>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<LessCommonAntidepressants>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<LoginInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Macro>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterActionPermission>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterAdjustmentGroupCode>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterAppointmentType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterCardType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterCity>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterClaimStatus>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterColors>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterCountries>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDegree>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDiagnosisCode>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDiagnosisDisease>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDiagnosisPlan>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDiagnosisStatus>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterDocumentType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterEthinicity>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterGender>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterGenderExpression>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterICDCode>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterIllnessAndSymptoms>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterLabsTestType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterLanguage>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterLateCancellationPlan>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterLocations>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterMaritalStatus>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterModality>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterModifiers>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterModuleType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPaymentTypes>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPayRollgroups>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPlaceOfService>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPrescribeClinician>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPronouns>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterPsychotherapy>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterRace>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterRecurringSchedule>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterReferalSource>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterRelationship>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterRoles>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterScreeningToolQuestions>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterScreeningType>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterScreenPermission>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterServices>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterSpecialitys>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterState>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterSuffix>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterTerminationReason>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterTimeZone>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MasterWeekDays>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MedicalHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MedicationOrAssistedTreatments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MeetingDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MentalExamination>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MentalStatusExamination>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MentalType>().HasQueryFilter(p => !p.IsDeleted);
            //builder.Entity<Message>().HasQueryFilter(p => !p.IsDeleted);
            //builder.Entity<MessageDocuments>().HasQueryFilter(p => !p.IsDeleted);
            //builder.Entity<MessageRecepient>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MiscellaneousNote>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MoodStabilizersAntipsychotics>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<MoodStabilizersOrAnticonvulsants>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<NotesForClaim>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgFacilitiesSetupInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgFacilitySetupLocations>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgFacilitySetupPayToAddress>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberAvailability>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberContactInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberContactInfoLocation>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberEducationAndCred>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMembersDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMembersDocuments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMembersServices>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMembersSpeciality>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgMemberUser>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgThirdPartyConfiguration>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Others>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OtherSocialHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OtherSubstancesAbuseHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ParentScreenChildMapping>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PatientEncounter>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PaymentDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PaymentInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Permissions>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PracticeAssignment>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PreviousPsychotropicMedicationMaster>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Procedure>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNoteAddendum>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNoteAllergy>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNoteDiagnosis>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNoteMedication>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNotes>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ProgressNotesLog>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PsychiatricEvaluationTable>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PsychiatricHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PsychiatricProgressNote>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Psychotherapy>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<RecordingDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<RecurringAppointment>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ReferralSource>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<RelationShipHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ReleaseOfInformationInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ReviewOfSystems>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ReviewOfSystemsFields>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ReviewOfSystemsSection>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Roles>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ScreeningToolAnswers>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<ScreeningToolInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<Sedatives>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SitePreference>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SubmittedClaimInsuranceInfo>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SubmittedClaims>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SubstanceAbuseHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SuicideAndPrevention>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SuicidePreventionFields>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SuicidePreventionSection>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicket>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicketActivity>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicketCommentDocument>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicketComments>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicketContactPersonDetails>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<SupportTicketDocument>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TelephoneEncounterNote>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TherapyIntakeNotes>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TherapyProgressNotes>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TranquilizersOrAntiAnxietyAgents>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TreatmentFocus>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TreatmentGoal>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<TreatmentPlan>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<UpdateHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<User>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<UserPasswordHistory>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgGroupAssignment>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgPatientGroupEnrollment>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgGroupAttendanceSetting>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<OrgGroupRecordAttendance>().HasQueryFilter(p => !p.IsDeleted);
        }
        #endregion
    }
}
