using App.Common.Models;
using App.Core.Models.Patient.BookAppointment;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IBookAppointmentService
    {
        Task<AppResponse<List<ProviderListForPatient>>> GetProviderListforPatient(int organizationId, int? providerId);
        Task<AppResponse<AgencyClientAppointmentDto>> GetAppointmentFees(int appointmentTypeId);
        Task<AppResponse<OrgMemberContactInfoLocationResult>> GetOrgMemberAvailabilityLocationById(int locationId, int AgencyMemberId, string offset, DateTime startDate);
        Task<AppResponse<bool>> CheckProviderAvailibility(int orgId, string offset, DateTime startDateTime);
        Task<AppResponse<AgencyClientAppointmentDto>> GetPatientLastAppointmentDetails(int clientId, int orgMemberId);
        Task<AppResponse<List<NewVisitFee>>> GetFeesForNewVisit(int orgMemberId, int orgId);
    }
}
