using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Helpers;
using App.Core.Interfaces.Agency.ClientDetails;
using App.Core.Models.Agency.ClientDetails;
using Dapper;
using Domain.Entities.Patient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency.ClientDetails
{
    [TransientService]
    public class ManageClientSevice : IManageClientSevice
    {
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IOrganizationRepository<ClientInfo> _repository;
        private readonly ILogger<ManageClientSevice> _logger;
        private readonly IAppMasterDbContext _masterContext;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly ISaveGetFiles _saveGetFiles;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateProvider _emailTemplateProvider;


        public ManageClientSevice(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IAppMasterDbContext masterContext, IOrganizationRepository<ClientInfo> repository, ILogger<ManageClientSevice> logger,
             Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment,
             ISitePreferenceService sitePreferenceService, IFileOperationService fileOperationService, ISaveGetFiles saveGetFiles
            , IEmailService emailService,
              IEmailTemplateProvider emailTemplateProvider)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _masterContext = masterContext;
            _repository = repository;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _saveGetFiles = saveGetFiles;
            _emailService = emailService;
            _emailTemplateProvider = emailTemplateProvider;
        }


        public async Task<AppResponse<ClientInfoDto>> AddUpdateClientInfo(ClientInfoDto clientInfoDto)
        {
            string password = "", PlainPassword = "";
            if (clientInfoDto.Action == "A")
            {
                Random rnd = new Random();
                string formattedFirstName = char.ToUpper(clientInfoDto.FirstName[0]) + clientInfoDto.FirstName.Substring(1).ToLower();

                formattedFirstName = formattedFirstName.Length > 8
                                            ? formattedFirstName.Substring(0, 8)
                                            : formattedFirstName.PadRight(8, 'X');

                string randomNumberStr = rnd.Next(1111, 9999).ToString();

                int totalLength = formattedFirstName.Length + randomNumberStr.Length + 1;

                if (totalLength > 14)
                {
                    PlainPassword = formattedFirstName + "@" + randomNumberStr.Substring(0, 14 - formattedFirstName.Length - 1);
                }
                else if (totalLength < 8)
                {
                    PlainPassword = (formattedFirstName + "@" + randomNumberStr).PadRight(8, 'X');
                }
                else
                {
                    PlainPassword = formattedFirstName + "@" + randomNumberStr;
                }
            }


            var guardianDetails = XmlSerializerHelper.GetXmlString(clientInfoDto.GuardianDetailsDto);
            var practiceAssignment = XmlSerializerHelper.GetXmlString(clientInfoDto.PracticeAssignmentDto);
            var referralSourceDetails = XmlSerializerHelper.GetXmlString(clientInfoDto.ReferralSourceDto);

            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                ClientId = clientInfoDto.ClientId,
                OrganizationId = _currentUserService.OrganizationId,
                //ImageUrl ="",
                MRN = clientInfoDto.MRN,
                PreferredName = clientInfoDto.PreferredName,
                FormerNames = clientInfoDto.FormerNames,
                DOB = clientInfoDto.DOB,
                LastName = clientInfoDto.LastName,
                FirstName = clientInfoDto.FirstName,
                MiddleInitail = clientInfoDto.MiddleInitial,
                Suffix = clientInfoDto.Suffix,
                GenderAssignedId = clientInfoDto.GenderAssignedId,
                GenderExpressionId = clientInfoDto.GenderExpressionId,
                SSN = clientInfoDto.SSN,
                MaritalStatusId = clientInfoDto.MaritalStatusId,
                RaceId = clientInfoDto.RaceId,
                EthinicityId = clientInfoDto.EthinicityId,
                IsSignatureOnFile = clientInfoDto.IsSignatureOnFile,
                IsNoticesOnFile = clientInfoDto.IsNoticesOnFile,
                HasPortalAccess = clientInfoDto.HasPortalAccess,
                IsLock = clientInfoDto.IsLock,
                PronounsId = clientInfoDto.PronounsId,
                EmailId = clientInfoDto.EmailId,
                Password = PlainPassword,
                //FinancialSignatureData = "",
                Notes = clientInfoDto.Notes,
                SelfPay = clientInfoDto.SelfPay,
                Username = clientInfoDto.Username,
                VersionId = 0,
                TimeZoneId = clientInfoDto.TimeZoneId,
                TimeZoneName = clientInfoDto.TimeZoneName,
                ScreenName = clientInfoDto.ScreenName,

                IsActive = clientInfoDto.IsActive,
                IsDeleted = clientInfoDto.IsDeleted,
                IpAddress = _currentUserService.IpAddress,
                action = clientInfoDto.ClientId == 0 || clientInfoDto.ClientId == null ? "A" : "U",
            };


            var response = connection.QueryFirstOrDefaultAsync<dynamic>(
                        "usp_SaveClientDemographicDetails",
                        dbParams,
                        commandType: CommandType.StoredProcedure
                    ).Result;
            int responsStatus = Convert.ToInt32(response.Status);
            clientInfoDto.ClientId = Convert.ToInt32(response.ClientId);

            if (responsStatus == 200 && clientInfoDto.Action != "D")
            {
                if (!String.IsNullOrEmpty(clientInfoDto.ImageData) || !String.IsNullOrEmpty(clientInfoDto.FinancialSignatureData))
                {
                    await SaveImage(clientInfoDto);
                }

                if ((clientInfoDto.GuardianDetailsDto?.Count ?? 0) > 0 || (clientInfoDto.PracticeAssignmentDto?.Count ?? 0) > 0 || (clientInfoDto.ReferralSourceDto?.Count ?? 0) > 0)
                {
                    var Params = new
                    {
                        UserId = _currentUserService.UserId,
                        IpAddress = _currentUserService.IpAddress,
                        Username = clientInfoDto.Username,
                        xml_GuardianDetails = guardianDetails,
                        xml_PracticeAssignment = practiceAssignment,
                        xml_ReferralSource = referralSourceDetails,
                        ScreenName = clientInfoDto.ScreenName,
                    };

                    var result = connection.QueryFirstOrDefaultAsync<dynamic>(
                                "usp_SaveClientDemographicOtherDetails",
                                Params,
                                commandType: CommandType.StoredProcedure
                            ).Result;
                    int resultStatus = Convert.ToInt32(result.Status);
                    if (resultStatus == 200)
                    {
                        return AppResponse.Success(clientInfoDto, response.Message, HttpStatusCodes.OK);
                    }
                    else
                    {
                        return AppResponse.Fail(clientInfoDto, result.Message, HttpStatusCodes.Forbidden);
                    }
                }
                return AppResponse.Success(clientInfoDto, response.Message, HttpStatusCodes.OK);
            }
            else
                return AppResponse.Fail(clientInfoDto, response.Message, HttpStatusCodes.Forbidden);

        }

        public async Task<AppResponse<string>> SaveImage(ClientInfoDto clientInfoDto)
        {
            AppResponse<string> response = new AppResponse<string>();

            var data = await _dbContext.Set<ClientInfo>().FirstOrDefaultAsync(x => x.ClientId == clientInfoDto.ClientId);
            if (data == null)
                return AppResponse.Fail("failure", $"Client request {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            if (!String.IsNullOrEmpty(clientInfoDto.ImageData) && String.IsNullOrEmpty(clientInfoDto.ImagePath))
            {
                data.ImageUrl = _saveGetFiles.SavePatientDocuments(clientInfoDto.ImageData, (int)clientInfoDto.ClientId);
            }
            else
            {
                data.ImageUrl = clientInfoDto.ImagePath;
            }
            if (!String.IsNullOrEmpty(clientInfoDto.FinancialSignatureData) && String.IsNullOrEmpty(clientInfoDto.FinancialSignaturePath))
            {
                data.FinancialSignatureData = _saveGetFiles.SavePatientDocuments(clientInfoDto.FinancialSignatureData, (int)clientInfoDto.ClientId);
            }
            else
            {
                data.FinancialSignatureData = clientInfoDto.FinancialSignaturePath;
            }
            await _repository.UpdateAsync(data);

            return AppResponse.Success("success", $"Client request {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);

        }

        public async Task<PagedResultDto<ClientInfoDto>> GetAllClientInfo(PageFilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };

            var records = await connection.QueryAsync<ClientInfoDto>(
                "usp_GetClientDemographicInfo",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<ClientInfoDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.totalrecords ?? 0,
            };
            return dataBaseResponse;
        }


        public async Task<AppResponse> SendClientCredentialsMail(SendClientCredRequestDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = request.ClientId,
            };

            using (var multi = await connection.QueryMultipleAsync(
                         "usp_GetClientDemographicInfoById",
                         dbParams,
                         commandType: CommandType.StoredProcedure)
            )
            {
                var response = multi.ReadSingleOrDefault<ClientInfoDto>();


                if (response == null)
                    return AppResponse.Response(false, "Something went wrong.");
                var subject = "Resend Credentials";
                var body = new StringBuilder();
                body.AppendFormat("Hi {0},", response.FirstName + " " + response.LastName);
                body.Append("<br />");
                body.Append("<br />");
                body.Append("Welcome To Parinda");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("UserName/Email : " + response.Username);
                body.Append("<br />");
                body.Append("Password : " + response.Password);
                body.Append("<br />");
                body.Append("<br />");
                body.Append("To login in TriSpire, click on the following link bellow:");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("<br />");
                body.Append("<a style='color:blue;' href=" + request.Url + ">Click Here</a>");

                var options = new EmailOptions
                {
                    Body = body.ToString(),
                    Subject = subject,
                    RecipientEmails = new string[]
                {
                    response.Username //work as email
                }
                };

                var result = await _emailService.SendEmailAsync(options);

                if (!result)
                    return AppResponse.Response(false, "Error while sending an email.");

                return AppResponse.Response(true, "credential send");
            }

        }

        public async Task<AppResponse<ClientInfoDto>> GetClientInfoById(int clientid)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                Clientid = clientid,
            };

            using (var multi = await connection.QueryMultipleAsync(
                              "usp_GetClientDemographicInfoById",
                              dbParams,
                              commandType: CommandType.StoredProcedure)
                 )
            {
                var response = multi.ReadSingleOrDefault<ClientInfoDto>();
                response = response == null ? new ClientInfoDto() : response;
                response.Action = "U";
                if (!String.IsNullOrEmpty(response.ImageData))
                {
                    response.ImagePath = response.ImageData;
                    response.ImageData = _saveGetFiles.GetPatientDocuments(response.ImageData, clientid);
                }
                if (!String.IsNullOrEmpty(response.FinancialSignatureData))
                {
                    response.FinancialSignaturePath = response.FinancialSignatureData;
                    response.FinancialSignatureData = _saveGetFiles.GetPatientDocuments(response.FinancialSignatureData, clientid);
                }
                response.GuardianDetailsDto = multi.Read<GuardianDetailsDto>().ToList();
                response.ReferralSourceDto = multi.Read<ReferralSourceDto>().ToList();
                response.PracticeAssignmentDto = multi.Read<PracticeAssignmentDto>().ToList();

                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);
            }

        }

        public async Task<PagedResultDto<ClientInfoAndInsuranceResponse>> GetAllClientInfoAndInsuranceDetails(ClientsInfofilterDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParams = new
            {
                OrganisationId = request.OrganisationId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                SearchText = request.SearchText,
                ProviderId = request.ProviderId,
                status = request.RequestFilterClientInfo.Status,
                ClinicianId = request.RequestFilterClientInfo.Clinician,
                InsuranceProvider = request.RequestFilterClientInfo.InsuranceProvider,
                Phone = request.RequestFilterClientInfo.Phone,
                DOBStartDate = request.RequestFilterClientInfo.start
            };

            var records = await connection.QueryAsync<ClientInfoAndInsuranceResponse>(
                "[usp_GetClientInfoAndInsuranceInfo]",
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            var dataList = records.ToList();
            var dataBaseResponse = new PagedResultDto<ClientInfoAndInsuranceResponse>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.TotalRecords ?? 0,
            };
            return dataBaseResponse;
        }

        public async Task<AppResponse<string>> SetActiveInactiveClient(ClientRequestActiveDto request)
        {
            AppResponse<string> response = new AppResponse<string>();

            var data = await _dbContext.Set<ClientInfo>().FirstOrDefaultAsync(x => x.ClientId == request.ClientId);
            if (data == null)
                return AppResponse.Fail("failure", $"Client request {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            data.IsActive = request.IsActive;
            await _repository.UpdateAsync(data);

            return AppResponse.Success("success", $"Client request {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);

        }

        public async Task<AppResponse<string>> HasPortalAccess(ClientPortalAccessDto request)
        {
            AppResponse<string> response = new AppResponse<string>();

            var data = await _dbContext.Set<ClientInfo>().FirstOrDefaultAsync(x => x.ClientId == request.ClientId);
            if (data == null)
                return AppResponse.Fail("failure", $"Client request {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            data.HasPortalAccess = request.HasPortalAccess;
            await _repository.UpdateAsync(data);

            return AppResponse.Success("success", $"Client request {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);

        }

        public async Task<AppResponse<string>> SetClientAccountLockStatus(ClientRequestLockDto request)
        {
            AppResponse<string> response = new AppResponse<string>();

            var data = await _dbContext.Set<ClientInfo>().FirstOrDefaultAsync(x => x.ClientId == request.ClientId);
            if (data == null)
                return AppResponse.Fail("failure", $"Client Lock Status {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            data.IsLock = request.IsLock;
            await _repository.UpdateAsync(data);

            return AppResponse.Success("success", $"Client Lock Status {CommonMessageTemplates.UpdatedSuccessfully}", HttpStatusCodes.OK);
        }
        public async Task<string> GetImageData(string filename, int userId)
        {

            var result = _saveGetFiles.GetPatientDocuments(filename, userId);
            //var result = _saveGetFiles.GetRawImage(filename);
            await Task.Yield();
            return result;
        }
    }
}