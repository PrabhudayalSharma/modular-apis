using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.ReleaseOfInformation;
using Domain.Entities.Patient;
using Domain.Entities.SuperAdmin;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class ReleaseOfInformationService : IReleaseOfInformationService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly IOrganizationRepository<ReleaseOfInformationInfo> _repository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ReleaseOfInformationService> _logger;
        private readonly IConfiguration _configuration;
        private readonly ISaveGetFiles _saveGetFiles;
        private readonly IAppMasterDbContext _masterContext;

        public ReleaseOfInformationService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IOrganizationRepository<ReleaseOfInformationInfo> repository, ILogger<ReleaseOfInformationService> logger, IConfiguration configuration,
              IAppMasterDbContext masterContext, ISaveGetFiles saveGetFiles)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _logger = logger;
            _configuration = configuration;
            _saveGetFiles = saveGetFiles;
            _masterContext = masterContext;
        }

        public async Task<AppResponse<string>> AddUpdateReleaseOfInformation(ReleaseOfInformationDto request)
        {
            var data = _dbContext.Set<ReleaseOfInformationInfo>().Where(x => x.ReleaseOfInformationId == request.ReleaseOfInformationId && x.IsDeleted == false).FirstOrDefault();
            if (data != null)
            {
                if (!String.IsNullOrEmpty(request.PatientSignature))
                {
                    request.PatientSignature = _saveGetFiles.SavePatientDocuments(request.PatientSignature, request.ClientId);
                }
                if (!String.IsNullOrEmpty(request.WitnessSignature))
                {
                    request.WitnessSignature = _saveGetFiles.SavePatientDocuments(request.WitnessSignature, request.ClientId);
                }

                data.ReleaseOfInformationId = request.ReleaseOfInformationId;
                data.ClientId = request.ClientId;
                data.IsDeleted = false;
                data.IsActive = true;
                data.OrganizationId = _currentUserService.OrganizationId;
                data.LastModifiedBy = _currentUserService.UserId;
                data.LastModifiedOn = DateTime.Now;
                data.RelationshipId = request.RelationshipId;
                data.Name = request.Name;
                data.Address = request.Address;
                data.Phone = request.Phone;
                data.Fax = request.Fax;
                data.Email = request.Email;
                data.IsAuthorize = request.IsAuthorize;
                data.Purpose = request.Purpose;
                data.IsHealthInformation = request.IsHealthInformation;
                data.IsRecords = request.IsRecords;
                data.HealthRecords = request.HealthRecords;
                data.IsDateOfAuthorization = request.IsDateOfAuthorization;
                data.DateOfAuthorization = request.DateOfAuthorization;
                data.IsLLCFulfills = request.IsLLCFulfills;
                data.IsEventOccurs = request.IsEventOccurs;
                data.Event = request.Event;
                data.PatientSignature = request.PatientSignature;
                data.WitnessSignature = request.WitnessSignature;
                data.Date = request.Date;
                data.IsComplete = true;

                await _repository.UpdateAsync(data);

                // Sending mail
                //var data1 = _dbContext.Set<ReleaseOfInformationInfo>().Where(x => x.ReleaseOfInformationId == request.ReleaseOfInformationId&& x.IsDeleted == false).FirstOrDefault();
                //await SendEmail(data1.ProviderId, data1.OrganizationId);
                return AppResponse.Success("Success", "Release Of Information saved successfully", HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail("Fail", "Release Of Information was not saved", HttpStatusCodes.InternalServerError);
            }

        }

        public async Task<AppResponse<string>> AssignReleaseOfInformation(AssignReleaseOfInformationDto request)
        {
            ReleaseOfInformationInfo entity = new ReleaseOfInformationInfo()
            {
                ClientId = request.ClientId,
                OrganizationId = _currentUserService.OrganizationId,
                CreatedOn = DateTime.Now,
                IsComplete = false,
                Notes = request.Notes,
                ProviderId = request.ProviderId != null ? request.ProviderId : 0,
            };
            await _repository.AddAsync(entity);

            //var client = _dbContext.Set<ClientInfo>().Where(x => x.ClientId == request.ClientId).FirstOrDefault();
            //var subject = "SmartData Enterprises - Release Of Information! Do not reply. This inbox is not monitored.";
            //var buttonStyles = new StringBuilder();
            //buttonStyles.Append("color: white;");
            //buttonStyles.Append("background-color: #767676;");
            //buttonStyles.Append("padding: 5px;");
            //buttonStyles.Append("text-decoration: none;");
            //buttonStyles.Append("border-radius: 5px;");

            //var link = _configuration["Email_URL_Agency"];

            //var body = new StringBuilder();
            //body.AppendFormat("Hello  {0},", _cryptoManager.DecryptText($"{client.FirstName}") + " " + _cryptoManager.DecryptText($"{client.LastName}"));
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Please check, you haved received your ROI, fill it !");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("If you have any questions regarding your Release Of Information, kindly contact SmartData Enterprises at: (000) 000-0000.");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("Thank you, we look forward to seeing you soon!");
            //body.Append("<br />");
            //body.Append("<br />");
            //body.Append("-The IBH Team");
            //var bodycontent = body.ToString();
            //var result = await _sendGridEmail.SendMail(_cryptoManager.DecryptText($"{client.EmailId}"), subject, body.ToString(), string.Empty);

            return AppResponse.Success("Success", "Release Of Information Assigned successfully", HttpStatusCodes.OK);
        }

        public async Task<PagedResultDto<AssignReleaseOfInformationResponse>> GetReleaseOfInformationByClientId(PageFilterDto filter, int ClientId)
        {
            var dbList = await _repository.ListAsync(x => x.IsActive && !x.IsDeleted && x.ClientId == ClientId);
            var recordCount = dbList.Count;

            var paggedList = filter
                .GetPagedRecords(dbList.OrderByDescending(x => x.CreatedOn))
                .Select(x => x.Adapt<AssignReleaseOfInformationResponse>())
                .ToList();

            return filter.GetPage(paggedList, recordCount);
        }

        public async Task<AppResponse<ReleaseOfInformationDto>> GetReleaseOfInformationById(int ReleaseOfInformationId)
        {
            var roi = await _repository.FirstOrDefaultAsync(x => x.ReleaseOfInformationId == ReleaseOfInformationId);

            if (roi == null || !roi.IsActive || roi.IsDeleted)
            {
                return AppResponse.Fail<ReleaseOfInformationDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var roiDto = roi.Adapt<ReleaseOfInformationDto>();
            if (!string.IsNullOrEmpty(roiDto.PatientSignature))
            {
                roiDto.PatientSignature = _saveGetFiles.GetPatientDocuments(roiDto.PatientSignature, roiDto.ClientId);
            }
            if (!string.IsNullOrEmpty(roiDto.WitnessSignature))
            {
                roiDto.WitnessSignature = _saveGetFiles.GetPatientDocuments(roiDto.WitnessSignature, roiDto.ClientId);
            }

            return AppResponse.Success(roiDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<ReleaseInfoOrganizationDetails>> GetOrganizationEmailNumber(int OrganizationId)
        {
            var org = await _masterContext.Set<OrganizationsDetail>().FirstOrDefaultAsync(x => x.OrganizationId == OrganizationId);

            if (org == null)
            {
                return AppResponse.Fail<ReleaseInfoOrganizationDetails>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var orgDto = org.Adapt<ReleaseInfoOrganizationDetails>();
            return AppResponse.Success(orgDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
    }

}


