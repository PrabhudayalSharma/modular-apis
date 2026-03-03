using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Dapper;
using Domain.Entities.SuperAdmin;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.SuperAdmin
{
    [TransientService]
    public class OrganizationRequestService : IOrganizationRequestService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IEmailService _emailService;
        private readonly IMasterRepository<OrganizationRequest> _repository;
        private readonly ISitePreferenceService _sitePreferenceService;
        private readonly IFileOperationService _fileOperationService;
        private readonly IUserLogInService _userLogInService;

        public OrganizationRequestService
        (
            IDapperContext dapperContext,
            ICurrentUserService currentUserService,
            IEmailService emailService,
            IMasterRepository<OrganizationRequest> repository,
            ISitePreferenceService sitePreferenceService,
            IFileOperationService fileOperationService,
            IUserLogInService userLogInService
        )
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _emailService = emailService;
            _repository = repository;
            _sitePreferenceService = sitePreferenceService;
            _fileOperationService = fileOperationService;
            _userLogInService = userLogInService;
        }

        public async Task<AppResponse> DeleteRequest(int id)
        {
            var dbParams = new
            {
                RequestID = id,
                IsActive = false,
                IsDeleted = true,
                IpAddress = _currentUserService.IpAddress,
                action = "D"
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var restult = (
                await connection.QueryFirstOrDefaultAsync<AppResponse>
                (
                    DapperMasterConstants.usp_admSaveOrganizationRequestDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            return AppResponse.Response(restult.IsSuccess, restult.Message, (restult.IsSuccess == true ? HttpStatusCodes.OK : HttpStatusCodes.InternalServerError));
        }

        public async Task<AppResponse<OrganizationRequestDto>> GetRequestDetailById(int id)
        {

            var dbParams = new
            {
                pageNumber = 1,
                pageSize = 2,
                Id = id
            };

            OrganizationRequestDto model = null;
            using var connection = _dapperContext.CreateMasterConnection();

            var result = (
                await connection.QueryFirstOrDefaultAsync<OrganizationRequestDto>
                (
                    DapperMasterConstants.usp_admGetOrganizationRequestList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );
            if (!String.IsNullOrEmpty(result.Logo))
            {
                result.LogoPath = result.Logo;
                result.Logo = GetLogo(result);
            }
            if (result == null)
            {
                return AppResponse.Fail(result, $"Organization request {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
            else
            {
                model = result;

                return AppResponse.Success(result, $"Organization request {CommonMessageTemplates.Found}", HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<OrganizationRequestDto>> GetRequestList(PageFilterDto filter)
        {
            var dbParams = new
            {
                pageNumber = filter.PageNumber,
                pageSize = filter.PageSize,
                sortColumn = filter.SortColumn,
                sortOrder = filter.SortOrder,
                searchText = filter.SearchText
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var result = (
                await connection.QueryAsync<OrganizationRequestDto>
                (
                    DapperMasterConstants.usp_admGetOrganizationRequestList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList();

            return new PagedResultDto<OrganizationRequestDto>
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                Records = result,
                TotalRecords = result.FirstOrDefault()?.totalrecords ?? 0
            };
        }

        public async Task<AppResponse> SaveOrganizationRequest(OrganizationRequestDto organizationRequestsDTO)
        {
            if (!String.IsNullOrEmpty(organizationRequestsDTO.Logo) && String.IsNullOrEmpty(organizationRequestsDTO.LogoPath))
            {
                SaveLogo(organizationRequestsDTO);
            }
            else
            {
                organizationRequestsDTO.Logo = organizationRequestsDTO.LogoPath;
            }

            var dbParams = new
            {
                RequestID = organizationRequestsDTO.RequestID,
                OrganizationName = organizationRequestsDTO.OrganizationName,
                Address1 = organizationRequestsDTO.Address1,
                Address2 = organizationRequestsDTO.Address2,
                ApartmentNumber = organizationRequestsDTO.ApartmentNumber,
                City = organizationRequestsDTO.City,
                State = organizationRequestsDTO.State,
                CountryName = organizationRequestsDTO.CountryName,
                CountryID = organizationRequestsDTO.CountryID,
                StateID = organizationRequestsDTO.StateID,
                Zip = organizationRequestsDTO.Zip,
                ZipExtension = organizationRequestsDTO.ZipExtension,
                Latitude = organizationRequestsDTO.Latitude,
                Longitude = organizationRequestsDTO.Longitude,
                Description = organizationRequestsDTO.Description,
                Email = organizationRequestsDTO.Email,
                Favicon = organizationRequestsDTO.Favicon,
                Phone = organizationRequestsDTO.Phone,
                Fax = organizationRequestsDTO.Fax,
                Logo = organizationRequestsDTO.Logo,
                ContactPersonFirstName = organizationRequestsDTO.ContactPersonFirstName,
                ContactPersonLastName = organizationRequestsDTO.ContactPersonLastName,
                ContactPersonMiddleName = organizationRequestsDTO.ContactPersonMiddleName,
                ContactPersonPhoneNumber = organizationRequestsDTO.ContactPersonPhoneNumber,
                RequestType = organizationRequestsDTO.RequestType,
                OrganizationId = organizationRequestsDTO.OrganizationId,
                PlanId = organizationRequestsDTO.PlanId,
                ClientCount = organizationRequestsDTO.ClientCount,
                Status = organizationRequestsDTO.Status,
                UserId = _currentUserService.UserId,
                IsActive = organizationRequestsDTO.IsActive,
                IsDeleted = organizationRequestsDTO.IsDeleted,
                Businessname = organizationRequestsDTO.BusinessName,
                DatabaseDetailId = organizationRequestsDTO.DatabaseDetailId,
                UserName = organizationRequestsDTO.UserName,
                Password = organizationRequestsDTO.Password,
                IpAddress = _currentUserService.IpAddress,
                UserTimeZone = organizationRequestsDTO.UserTimeZone,
                action = organizationRequestsDTO.Action,
                ScreenName = organizationRequestsDTO.ScreenName
            };

            using var connection = _dapperContext.CreateMasterConnection();

            var restult = (
                await connection.QueryFirstOrDefaultAsync<dynamic>
                (
                    DapperMasterConstants.usp_admSaveOrganizationRequestDetails,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            );

            if (restult.IsSuccess == true && restult.OrganizationId > 0)
            {
                UserLoginDto userLogin = new UserLoginDto();
                userLogin.RoleId = 1;
                userLogin.OrganizationId = restult.OrganizationId;
                userLogin.Email = organizationRequestsDTO.UserName;
                userLogin.Password = organizationRequestsDTO.Password;
                userLogin.MobileNo = organizationRequestsDTO.Phone;
                // Assign ContactPersonFirstName and ContactPersonLastName from organizationRequestsDTO
                userLogin.FirstName = organizationRequestsDTO.ContactPersonFirstName;
                userLogin.LastName = organizationRequestsDTO.ContactPersonLastName;
                userLogin.UserTimeZone = organizationRequestsDTO.UserTimeZone;

                var userLoginResponse = await _userLogInService.AddUpdateUserLogin(userLogin);
            }

            return AppResponse.Response((restult.status == 200), restult.Message, (restult.status == 200 ? HttpStatusCodes.OK : HttpStatusCodes.InternalServerError));
        }

        public async Task<AppResponse<string>> SetActiveInActive(OrganizationRequestActiveDto request)
        {
            var result = await _repository
                 .FirstOrDefaultAsync(x => x.RequestID == request.Id);

            if (result == null)
                return AppResponse.Fail("failure", $"Organization request {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);

            result.IsActive = request.IsActive;
            result.IsDeleted = !request.IsActive;
            await _repository.UpdateAsync(result);

            return AppResponse.Success("success", $"Organization request {CommonMessageTemplates.DeletedSuccessfully}", HttpStatusCodes.OK);
        }

        private void SaveLogo(OrganizationRequestDto request)
        {
            try
            {
                var options = _sitePreferenceService
                    .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

                if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(request.Logo))
                    return;

                request.Logo = _fileOperationService.SaveRawFile(options, request.Logo);
            }
            catch
            {
            }
        }
        private string GetLogo(OrganizationRequestDto organizationRequestsDTO)
        {
            var options = _sitePreferenceService
                .GetPreferenceObject<AwsS3OptionsDto>(SitePreferenceOptions.aws_s3_options);

            if (options == null || !options.IsValid() || string.IsNullOrWhiteSpace(organizationRequestsDTO.Logo))
                return null;

            var fileDetail = _fileOperationService.GetRawFile(options, organizationRequestsDTO.Logo);

            organizationRequestsDTO.Logo = fileDetail.FileName;

            var fileDetailInstance = new FileDetailDto
            {
                FileData = fileDetail.FileData,
                ContentType = fileDetail.ContentType,
                FileName = fileDetail.FileName
            };

            organizationRequestsDTO.Logo = fileDetailInstance.ToBase64String();

            return organizationRequestsDTO.Logo;
        }
    }
}
