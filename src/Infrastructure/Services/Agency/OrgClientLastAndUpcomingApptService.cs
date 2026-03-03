using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Appointment;
using Dapper;
using Domain.Entities.Patient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class OrgClientLastAndUpcomingApptService : IOrgClientLastAndUpcomingApptService
    {
        private readonly IConfiguration _configuration;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientAppointments> _repository;
        private readonly ILogger<OrgClientLastAndUpcomingApptService> _logger;
        private readonly ISaveGetFiles _saveGetFiles;


        public OrgClientLastAndUpcomingApptService(IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ClientAppointments> repository, ILogger<OrgClientLastAndUpcomingApptService> logger, ISaveGetFiles saveGetFiles
             )
        {
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _saveGetFiles = saveGetFiles;
        }
        public async Task<AppResponse<List<LastAndUpcomingApptDto>>> GetClientLastAndUpcomingAppointments(int clientId, int organizationId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                ClientId = clientId,
                OrganizationId = organizationId
            };

            var records = await connection.QueryAsync<LastAndUpcomingApptDto>(
                "usp_GetOneLastAndOneUpcomingAppointments",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();

            if (!dataList.Any())
            {
                return AppResponse.Fail<List<LastAndUpcomingApptDto>>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
            foreach (var appointment in dataList)
            {
                if (!string.IsNullOrEmpty(appointment.PatientProfileImg))
                {
                    appointment.PatientProfileImg = _saveGetFiles.GetPatientDocuments(appointment.PatientProfileImg, clientId);
                }

                if (!string.IsNullOrEmpty(appointment.ProviderProfileImg))
                {
                    appointment.ProviderProfileImg = _saveGetFiles.GetPatientDocuments(appointment.ProviderProfileImg, clientId);
                }
            }
            return AppResponse.Success<List<LastAndUpcomingApptDto>>(dataList, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }

    }
}
