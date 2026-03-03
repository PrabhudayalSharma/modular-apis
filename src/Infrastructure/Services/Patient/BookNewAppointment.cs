using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.BookAppointment;
using Dapper;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class BookNewAppointment : IBookAppointmentService
    {
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ILogger<MedicalHistoryService> _logger;

        public BookNewAppointment
        (
            IDapperContext dapperContext,
            IAppOrganizationDbContext dbContext,
            ILogger<MedicalHistoryService> logger
        )
        {
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<AppResponse<List<ProviderListForPatient>>> GetProviderListforPatient(int organizationId, int? providerId)
        {
            // Initialize the response DTO
            var providerListForPatient = new List<ProviderListForPatient>();
            var memberSpecialities = new List<MemberSpeciality>();
            var memberAvailabilities = new List<MemberAvailability>();

            try
            {
                using var connection = _dapperContext.CreateOrganizationConnection();

                if (providerId == 0)
                {
                    providerId = null;
                }

                var dbParams = new
                {
                    OrganizationId = organizationId,
                    OrgMemberUserId = providerId
                };

                using var result = await connection.QueryMultipleAsync("[dbo].[pat_GetProvidersForPatient]", dbParams, commandType: CommandType.StoredProcedure);
                providerListForPatient = result.Read<ProviderListForPatient>().ToList();
                memberSpecialities = result.Read<MemberSpeciality>().ToList();
                memberAvailabilities = result.Read<MemberAvailability>().ToList();

                foreach (var provider in providerListForPatient)
                {
                    provider.MemberSpecialities = memberSpecialities
                        .Where(s => s.OrgMemberUserId == provider.OrgMemberUserId)
                        .ToList();

                    provider.MemberAvailabilities = memberAvailabilities
                        .Where(a => a.OrgMemberUserId == provider.OrgMemberUserId)
                        .ToList();
                }

                // Return the success response with the provider list
                return AppResponse.Success(providerListForPatient, CommonMessageTemplates.Found);
            }
            catch (Exception ex)
            {
                // Log the error and return an error response
                string msg = "Error in retrieving providers for patient";
                _logger.LogError(ex, msg); // Log the exception with message

                return AppResponse.Fail(providerListForPatient, CommonMessageTemplates.InternalServerError);
            }
        }

        public async Task<AppResponse<AgencyClientAppointmentDto>> GetAppointmentFees(int appointmentTypeId)
        {
            var data = await _dbContext.Set<AppointmentTypeInfo>()
                .FirstOrDefaultAsync(x => x.AppointmentTypeId == appointmentTypeId);

            if (data == null)
            {
                return AppResponse.Success<AgencyClientAppointmentDto>
                (
                    null,
                    "Appointment type not found.",
                    HttpStatusCodes.NotFound
                );
            }

            var appointmentDetail = data.Adapt<AgencyClientAppointmentDto>();
            return AppResponse.Success(appointmentDetail, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<OrgMemberContactInfoLocationResult>> GetOrgMemberAvailabilityLocationById(int locationId, int agencyMemberId, string offset, DateTime startDate)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrgMemberId = agencyMemberId,
                LocationId = locationId,
                TimeZone = offset,
                StartDate = startDate,
                duration = 10
            };

            // Execute stored procedure and retrieve multiple result sets
            var response = await connection.QueryMultipleAsync
            (
                "OrgMemberContactInfoLocation",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            // Read availability information (first result set)
            var availability = await response.ReadSingleOrDefaultAsync<OrgMemberAvailabilityDto>();

            // Read available slots (second result set)
            var availableSlots = (await response.ReadAsync<AvailableSlotDto>()).ToList();

            // Combine into a single result object
            var result = new OrgMemberContactInfoLocationResult
            {
                Availability = availability,
                AvailableSlots = availableSlots
            };

            return AppResponse.Success(result, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

        public async Task<AppResponse<bool>> CheckProviderAvailibility(int orgId, string offset, DateTime startDateTime)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrgMemberId = orgId,
                TimeZone = offset,
                StartDateTime = startDateTime
            };

            // Execute stored procedure and retrieve multiple result sets
            var response = await connection.QueryAsync
            (
                DapperConstants.pat_CheckProviderAvailability,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (response == null || !response.Any())
            {
                return AppResponse.Success(true, CommonMessageTemplates.NotFound, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Success(false, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
        }

        public async Task<AppResponse<AgencyClientAppointmentDto>> GetPatientLastAppointmentDetails(int clientId, int orgMemberId)
        {
            var lastAppointmentData = new AgencyClientAppointmentDto();
            var data = await _dbContext.Set<ClientAppointments>()
                .Where(x => x.ClientId == clientId
                            && x.OrganizationId == orgMemberId
                            && x.IsActive
                            && !x.IsDeleted)
                .OrderBy(x => x.StartDate)
                .LastOrDefaultAsync();

            if (data != null)
            {
                lastAppointmentData = data.Adapt<AgencyClientAppointmentDto>();
                return AppResponse.Success(lastAppointmentData, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail(lastAppointmentData, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);
            }
        }

        public async Task<AppResponse<List<NewVisitFee>>> GetFeesForNewVisit(int orgMemberId, int orgId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                OrgMemberId = orgMemberId,
                OrganizatonId = orgId
            };

            // Execute stored procedure and retrieve multiple result sets
            var response = (await connection.QueryAsync<NewVisitFee>
            (
                DapperConstants.pat_GetFeesForNewVisit,
                dbParams,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
    }
}
