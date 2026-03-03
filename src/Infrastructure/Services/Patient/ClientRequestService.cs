using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Helpers;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Patient
{
    [TransientService]
    public class ClientRequestService : IClientRequestService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizatinService _organizatinService;
        private readonly App.Core.Interfaces.SuperAdmin.IOrganizationsService _superorganizatinService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;


        public ClientRequestService(IEmailService emailService, IEmailTemplateProvider emailTemplateProvider,
            IOrganizatinService organizatinService, IDapperContext dapperContext,
            ICurrentUserService currentUserService, App.Core.Interfaces.SuperAdmin.IOrganizationsService superorganizatinService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _organizatinService = organizatinService;
            _emailService = emailService;
            _emailTemplateProvider = emailTemplateProvider;
            _superorganizatinService = superorganizatinService;
        }

        public async Task<AppResponse<ClientRequestDto>> AddUpdateClientRequest(ClientRequestDto clientRequestDto)
        {
            var organizationId = _organizatinService.OrganizationId;
            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(organizationId);


            var dbParams = new
            {
                ClientRequestId = clientRequestDto.ClientRequestId,
                FirstName = clientRequestDto.FirstName,
                MiddleName = clientRequestDto.MiddleName,
                LastName = clientRequestDto.LastName,
                PreferredName = clientRequestDto.PreferredName,
                Suffix = clientRequestDto.Suffix,
                GenderId = clientRequestDto.GenderId,
                DateOfBirth = clientRequestDto.DateOfBirth,
                ssn = clientRequestDto.SSN,
                CountryName = clientRequestDto.CountryName,
                StreetAddress = clientRequestDto.StreetAddress,
                City = clientRequestDto.City,
                State = clientRequestDto.State,
                CountryId = clientRequestDto.CountryId,
                StateId = clientRequestDto.StateId,
                Zip = clientRequestDto.Zip,
                MobileNo = clientRequestDto.MobileNo,
                Reason = clientRequestDto.Reason,
                PersonalEmail = clientRequestDto.PersonalEmail,
                InsuranceCompany = clientRequestDto.InsuranceCompany,
                InsuranceID = clientRequestDto.InsuranceID,
                GroupNumber = clientRequestDto.GroupNumber,
                PolicyholderFName = clientRequestDto.PolicyholderFName,
                PolicyholderLName = clientRequestDto.PolicyholderLName,
                PhDateOfBirth = clientRequestDto.PhDateOfBirth,
                OrganizationId = organizationId,
                IpAddress = _currentUserService.IpAddress,
                status = clientRequestDto.Status,
                UserId = _currentUserService.UserId,
            };
            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>
        (
            DapperConstants.usp_adm_SaveClientRequest,
            dbParams,
            commandType: CommandType.StoredProcedure
        );
            clientRequestDto.OrganizationId = organizationId;

            if (result == null)
                return AppResponse.Fail(clientRequestDto, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            if (!result.IsSuccess)
                return AppResponse.Fail(clientRequestDto, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));
            clientRequestDto.Status = clientRequestDto.Status == "" ? "Inprogress" : clientRequestDto.Status;
            clientRequestDto.ClientRequestId = result.Data;
            await SendRequestStatusEmailAsync(_emailService, _emailTemplateProvider, clientRequestDto, _superorganizatinService, "");

            return AppResponse.Success(clientRequestDto, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));

        }

        public async Task<AppResponse<ClientResponseDto>> GetClientRequestById(int clientRequestId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                ClientRequestId = clientRequestId,
                OrganizationId = _currentUserService.OrganizationId
            };

            var result = await connection.QueryFirstOrDefaultAsync<ClientResponseDto>
            (
                DapperConstants.usp_adm_GetClientRequestList,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            if (result == null)
                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);

            return AppResponse.Success(result);
        }

        public async Task<PagedResultDto<ClientResponseDto>> GetClientRequestList(PageFilterRequest filter)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var dbParams = new
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                SortColumn = filter.SortColumn,
                SortOrder = filter.SortOrder,
                SearchText = filter.SearchText,
                OrganizationId = _currentUserService.OrganizationId
            };

            var result = (
                await connection.QueryAsync<ClientResponseDto>
                (
                    DapperConstants.usp_adm_GetClientRequestList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<ClientResponseDto>
            {
                Records = result,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalRecords = result.FirstOrDefault()?.TotalRecord ?? 0,
            };
        }

        private static async Task SendRequestStatusEmailAsync
           (
               IEmailService emailService,
               IEmailTemplateProvider emailTemplateProvider,
               ClientRequestDto clientRequestDto,
               App.Core.Interfaces.SuperAdmin.IOrganizationsService organizationsService,
               string initationUrl
           )
        {

            var templateContents = emailTemplateProvider
                .GetTemplateContents(clientRequestDto.Status.ToLower() == "inprogress" ? EmailTemplateOptions.PatientRegistrationAck : (clientRequestDto.Status.ToLower() == "approved" ? EmailTemplateOptions.PatientRegistrationWelcome : EmailTemplateOptions.PatientRegistrationDecline));


            if (string.IsNullOrWhiteSpace(templateContents))
                return;

            var organization = await organizationsService.GetOrganizationDetailsById(clientRequestDto.OrganizationId);
            var organizationName = organization.Data.OrganizationName;
            var tokens = new Dictionary<string, string>
            {


                { "{{patient_name}}", clientRequestDto.PreferredName },
                 { "{{organization_team}}", organizationName },
            };

            foreach (var item in tokens)
                templateContents = templateContents.Replace(item.Key, item.Value);
            var subject = "Thank You";
            if (clientRequestDto.Status == "Approved")
            {
                subject = "Welcome to " + organizationName;
            }
            else if (clientRequestDto.Status == "Declined")
            {
                subject = "Your Request for Registration";
            }
            var contents = templateContents;

            var options = new EmailOptions
            {
                Body = contents,
                Subject = subject,
                RecipientEmails = new string[] { clientRequestDto.PersonalEmail }
            };

            _ = await emailService.SendEmailAsync(options);
        }
    }
}
