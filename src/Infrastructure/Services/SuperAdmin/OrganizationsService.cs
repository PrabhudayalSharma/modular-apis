using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin.Organizations;
using Dapper;
using Domain.Entities.SuperAdmin;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class OrganizationsService : IOrganizationsService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMasterRepository<Organizations> _repository;
        private readonly ILogger<OrganizationsService> _logger;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;

        public OrganizationsService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             IMasterRepository<Organizations> repository, ILogger<OrganizationsService> logger, ISitePreferenceService sitePreferenceService,
            IFileOperationService fileOperationService)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _repository = repository;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _logger = logger;

        }
        public async Task<AppResponse<OrganizationsDto>> AddUpdateDeleteOrganization(OrganizationsDto organizationRequestsDTO)
        {
            using var connection = _dapperContext.CreateMasterConnection();
            if (!String.IsNullOrEmpty(organizationRequestsDTO.ImagePath) && String.IsNullOrEmpty(organizationRequestsDTO.ImageUrl))
            {
                SaveLogo(organizationRequestsDTO);
            }
            else
            {
                organizationRequestsDTO.ImagePath = organizationRequestsDTO.ImageUrl;
            }
            var dbParams = new
            {
                UserId = _currentUserService.UserId,
                OrganizationId = organizationRequestsDTO.OrganizationId,
                UserName = organizationRequestsDTO.UserName,
                Password = organizationRequestsDTO.Password,
                isLoginFirstTime = organizationRequestsDTO.isLoginFirstTime,
                Token = organizationRequestsDTO.Token,
                ResetToken = organizationRequestsDTO.ResetToken,
                IpAddress = _currentUserService.IpAddress,
                UserTimeZone = organizationRequestsDTO.UserTimeZone,
                IsActive = organizationRequestsDTO.IsActive,
                IsDeleted = organizationRequestsDTO.IsDeleted,
                action = organizationRequestsDTO.Action,

                // OrganizationDetails
                OrganizationName = organizationRequestsDTO.OrganizationName,
                OrganizationDetails = organizationRequestsDTO.OrganizationDetails,
                Email = organizationRequestsDTO.Email,
                MobileNo = organizationRequestsDTO.MobileNo,
                Address = organizationRequestsDTO.Address,
                ImagePath = organizationRequestsDTO.ImagePath,
                ContactPersonFirstName = organizationRequestsDTO.ContactPersonFirstName,
                ContactPersonMiddleName = organizationRequestsDTO.ContactPersonMiddleName,
                ContactPersonLastName = organizationRequestsDTO.ContactPersonLastName,
                ContactPersonEmail = organizationRequestsDTO.ContactPersonEmail,
                ContactPersonMobileNo = organizationRequestsDTO.ContactPersonMobileNo,
                CountryID = organizationRequestsDTO.CountryID,
                StateID = organizationRequestsDTO.StateID,
                City = organizationRequestsDTO.City,
                DatabaseDetailId = organizationRequestsDTO.DatabaseDetailId ?? 0,
                ContactPersonSuffix = organizationRequestsDTO.ContactPersonSuffix,
                OrganizationTypeId = organizationRequestsDTO.OrganizationTypeId,
                OrganizationAccountNumber = organizationRequestsDTO.OrganizationAccountNumber,
                VIP = organizationRequestsDTO.VIP,
                ZipCode = organizationRequestsDTO.ZipCode,
                ZipExtension = organizationRequestsDTO.ZipExtension,
                OpeningTime = organizationRequestsDTO.OpeningTime,
                Businessname = organizationRequestsDTO.BusinessName,

                State = organizationRequestsDTO.State,
                CountryName = organizationRequestsDTO.CountryName,
                ScreenName = organizationRequestsDTO.ScreenName,
            };

            var response = (
                await connection.QueryFirstOrDefaultAsync<dynamic>
                (
                    DapperMasterConstants.usp_admSaveOrganization,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );
            int responsems = Convert.ToInt32(response.status);
            if (responsems == 200)
                return AppResponse.Success(organizationRequestsDTO, response.Message, HttpStatusCodes.OK);
            else
                return AppResponse.Fail(organizationRequestsDTO, response.Message, HttpStatusCodes.Forbidden);
        }

        public async Task<PagedResultDto<OrganizationResponseDto>> GetAllOrganizationDetails(PageFilterDto request)
        {
            using var connection = _dapperContext.CreateMasterConnection();
            var dbParams = new
            {
                pageNumber = request.PageNumber,
                pageSize = request.PageSize,
                sortColumn = request.SortColumn,
                sortOrder = request.SortOrder,
                searchText = request.SearchText,
            };
            var records = await connection.QueryAsync<OrganizationResponseDto>(
                "usp_admGetOrganizationDetails",
                dbParams,
                commandType: CommandType.StoredProcedure
            );
            var dataList = records.ToList();
            var organizationResponse = new PagedResultDto<OrganizationResponseDto>
            {
                //DataList = records.ToList(),  
                Records = dataList,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = dataList.FirstOrDefault()?.total_record ?? 0,
            };
            return organizationResponse;
        }

        public async Task<AppResponse<OrganizationResponseIDDto>> GetOrganizationDetailsById(int organizationId)
        {
            using var connection = _dapperContext.CreateMasterConnection();
            var dbParams = new
            {
                OrganizationId = organizationId,
            };
            var response = connection.QueryFirstOrDefaultAsync<OrganizationResponseIDDto>(
                          "usp_GetOrganizationDetailsById",
                          dbParams,
                          commandType: CommandType.StoredProcedure
                      ).Result;

            if (!String.IsNullOrEmpty(response.ImagePath))
            {
                response.ImageUrl = response.ImagePath;
                response.ImagePath = GetLogo(response);
            }

            if (response != null)
            {
                return AppResponse.Success(response, CommonMessageTemplates.Found, HttpStatusCodes.OK);

            }
            else
            {
                return AppResponse.Fail(response, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }
        }

        public async Task<AppResponse<string>> SetActiveInactiveOrganization(SetActiveInactiveOrganization request)
        {
            var data = await _repository.GetByIdAsync(request.OrganizationId);

            if (data != null)
            {
                data.IsActive = request.IsActive;
                await _repository.UpdateAsync(data);

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Organization {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);
                }
                else
                {
                    return AppResponse.Success("", $"Organization {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);
                }
            }
            else
            {
                return AppResponse.Fail("", $"Organization {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
        private void SaveLogo(OrganizationsDto request)
        {
            try
            {
                var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

                if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(request.ImagePath))
                    return;

                request.ImagePath = _fileOperationService.SaveRawFile(options, request.ImagePath);
            }
            catch
            {
            }
        }
        private string GetLogo(OrganizationResponseIDDto organizationDTO)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(organizationDTO.ImagePath))
                return null;

            var fileDetail = _fileOperationService.GetRawFile(options, organizationDTO.ImagePath);
            organizationDTO.ImagePath = fileDetail.FileName;
            var fileDetailInstance = new FileDetailDto
            {
                FileData = fileDetail.FileData,
                ContentType = fileDetail.ContentType,
                FileName = fileDetail.FileName
            };

            organizationDTO.ImagePath = fileDetailInstance.ToBase64String();

            return organizationDTO.ImagePath;
        }
    }
}
