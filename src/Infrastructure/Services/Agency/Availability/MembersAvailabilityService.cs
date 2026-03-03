using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency.Availability;
using App.Core.Models.Agency.Availabilty;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
namespace Infrastructure.Services.Agency.Availability
{
    [TransientService]
    public class MembersAvailabilityService : IMembersAvailabilityService
    {
        private readonly IAppOrganizationDbContext _organizationdbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IEmailService _emailService;
        private readonly IDapperContext _dapperContext;
        public MembersAvailabilityService(IAppOrganizationDbContext organizationdbContext, ICurrentUserService currentUserService,
       IEmailService emailService, IDapperContext dapperContext)
        {
            _organizationdbContext = organizationdbContext;
            _currentUserService = currentUserService;
            _emailService = emailService;
            _dapperContext = dapperContext;
        }
        public async Task<AppResponse<string>> CheckAppointmentAvailability(AppointmentAvailabilityStatusDto request)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.QueryAsync<MemberAvailabilityResponseDto>
            (
                  DapperConstants.usp_admGetMemberAvailabilityByDateTime,
                  new
                  {
                      MemberId = request.providerId.ToString(),
                      OrganizationId = _currentUserService.OrganizationId,
                      LocationId = request.LocationId,
                      Date = request.Date,
                      StartTime = request.startTime,
                      EndTime = request.EndTime,
                      timezone = request.Timezone
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<MemberAvailabilityResponseDto>();
            if (result.Count() > 0)
            {
                return AppResponse.Success("", $"Staff is {CommonMessageTemplates.Available}", HttpStatusCodes.OK);
            }
            else
            {
                return AppResponse.Fail("", $"Staff is {CommonMessageTemplates.NotAvailable}", HttpStatusCodes.NotFound);

            }
        }

        public async Task<PagedResultDto<MemberAvailabilityResponseDto>> GetAllMemberAvailability(AllMemberAvailabilityDto memberAvailabilityDto)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.QueryAsync<MemberAvailabilityResponseDto>
              (
                  DapperConstants.usp_admGetAllMemberAvailability,
                  new
                  {
                      PageNumber = memberAvailabilityDto.PageNumber,
                      PageSize = memberAvailabilityDto.PageSize,
                      SearchText = memberAvailabilityDto.SearchText,
                      OrganizationId = _currentUserService.OrganizationId
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<MemberAvailabilityResponseDto>();

            return new PagedResultDto<MemberAvailabilityResponseDto> { PageNumber = memberAvailabilityDto.PageNumber, PageSize = memberAvailabilityDto.PageSize, Records = result, TotalRecords = result.Count };

        }


        public async Task<List<TModel>> GetAvailabilityData<TModel>(int OrgMemberId, int? LocationId = null, bool? isAvailable = null)
        where TModel : class
        {

            using var connection = _dapperContext.CreateOrganizationConnection();
            var dbParameters = new DynamicParameters();
            dbParameters.Add("@MemberUserId", OrgMemberId);
            dbParameters.Add("@OrganizationId", _currentUserService.OrganizationId);
            if (LocationId != null)
                dbParameters.Add("@LocationId", LocationId);
            if (isAvailable != null)
                dbParameters.Add("@isAvailable", isAvailable);



            var result = (
              await connection.QueryAsync<TModel>
              (
                  DapperConstants.usp_admGetMemberAvailability,
                  dbParameters,
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<TModel>();

            return result;
        }
        public async Task<PagedResultDto<MemberAvailabilityResponseDto>> GetMemberAvailabilityById(int OrgMemberId)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = await GetAvailabilityData<MemberAvailabilityResponseDto>(OrgMemberId);

            return new PagedResultDto<MemberAvailabilityResponseDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public async Task<PagedResultDto<MemberAvailabilityList>> GetMemberAvailabilityListById(DaysAvailability DaysAvailability)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = await GetAvailabilityData<MemberAvailabilityList>(DaysAvailability.ProviderId, DaysAvailability.LocationId, true);

            return new PagedResultDto<MemberAvailabilityList> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public async Task<PagedResultDto<MemberAvailabilityResponseDto>> GetMemberAvailabilityLocationById(DaysAvailability DaysAvailability)
        {
            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = await GetAvailabilityData<MemberAvailabilityResponseDto>(DaysAvailability.ProviderId, DaysAvailability.LocationId);

            return new PagedResultDto<MemberAvailabilityResponseDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };

        }

        public async Task<AppResponse<MemberAvailabilityAndUnAvailability>> GetStaffAvailability(StaffAvailabilityInDateRangeDto request)
        {


            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
              await connection.QueryAsync<MemberAvailabilityResponseDto>
              (
                  DapperConstants.usp_admGetMemberAvailabilityByDates,
                  new
                  {
                      staffIds = request.StaffId,
                      OrganizationId = _currentUserService.OrganizationId,
                      LocationId = request.LocationId,
                      StartDate = request.StartDate.ToString("MM/dd/yyyy"),
                      EndDate = request.EndDate.ToString("MM/dd/yyyy")
                  },
                  commandType: CommandType.StoredProcedure
              )
          ).AsList<MemberAvailabilityResponseDto>();

            MemberAvailabilityAndUnAvailability response = new MemberAvailabilityAndUnAvailability();

            response.Availabilities = result.Where(s => s.type == "Availability").AsEnumerable().Select(x => new MemberAvailabilityVm
            {
                DayId = x.DayId,
                DayName = x.DayName,
                Date = (DateTime)x.Date,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                ProviderId = x.OrgMemberUserId ?? 0,
                LocationId = x.LocationId,
            }).ToList();

            response.UnAvailabilities = result.Where(s => s.type == "UnAvailability").AsEnumerable().Select(x => new MemberAvailabilityVm
            {
                DayId = x.DayId,
                DayName = x.DayName,
                Date = (DateTime)x.Date,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                ProviderId = x.OrgMemberUserId ?? 0,
                LocationId = x.LocationId,
            }).ToList();

            response.DaysAvailability = result.Where(s => s.type == "DayAvailability").AsEnumerable().Select(x => new MemberAvailabilityVm
            {
                DayId = x.DayId,
                DayName = x.DayName,
                Date = (DateTime)x.Date,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                ProviderId = x.OrgMemberUserId ?? 0,
                LocationId = x.LocationId,
            }).ToList();

            //return new PagedResultDto<MemberAvailabilityAndUnAvailability> { PageNumber = 1, PageSize = result.Count, Records = response, TotalRecords = result.Count };

            return AppResponse.Success(response, $"Member {CommonMessageTemplates.Found}", HttpStatusCodes.OK);

        }

        public async Task<AppResponse<MemberAvailabilityDto>> MemberAddUpdateAvailability(MemberAvailabilityDto OrgMemberAvailabilityDto)
        {

            string dayJsonString = JsonConvert.SerializeObject(OrgMemberAvailabilityDto.DayAvailabilities);
            string availabilityJsonString = JsonConvert.SerializeObject(OrgMemberAvailabilityDto.Availabilities);
            string unavailabilityJsonString = JsonConvert.SerializeObject(OrgMemberAvailabilityDto.UnAvailabilities);

            var dbParams = new
            {
                MemberUserId = OrgMemberAvailabilityDto.OrgMemberUserId,
                OrganizationId = _currentUserService.OrganizationId,
                LocationId = OrgMemberAvailabilityDto.OrgFacilitySetupId,
                DayJson = dayJsonString,
                AvailabilityJson = availabilityJsonString,
                NonAvailabilityJson = unavailabilityJsonString,
                UserId = _currentUserService.UserId,
                IpAddress = _currentUserService.IpAddress,
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var restult = (
               await connection.QueryFirstOrDefaultAsync<AppResponse>
               (
                   DapperConstants.usp_admSaveAvailability,
                   dbParams,
                   commandType: CommandType.StoredProcedure
               )
           );
            await Task.Delay(0);
            return AppResponse.Success(OrgMemberAvailabilityDto, $"Member Availability {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);


        }
    }
}
