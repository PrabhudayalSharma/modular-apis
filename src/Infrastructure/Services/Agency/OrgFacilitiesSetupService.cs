using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.FaciltitesSetUp;
using Domain.Entities.Organization;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class OrgFacilitiesSetupService : IOrgFacilitiesSetupService
    {
        private readonly ICryptoManager _cryptoManager;
        private readonly IDapperContext _dapperContext;
        private readonly IAppOrganizationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<OrgFacilitiesSetupService> _logger;

        public OrgFacilitiesSetupService(ICryptoManager cryptoManager, IDapperContext dapperContext, IAppOrganizationDbContext dbContext, ICurrentUserService currentUserService,
             ILogger<OrgFacilitiesSetupService> logger)
        {
            _cryptoManager = cryptoManager;
            _dapperContext = dapperContext;
            _dbContext = dbContext;
            _currentUserService = currentUserService;
            _logger = logger;

        }
        public async Task<AppResponse<OrgFacilitiesSetupDto>> AddUpdateDeleteOrgFacilitiesSetup(OrgFacilitiesSetupDto orgFacilitiesSetupDto)
        {
            OrgFacilitiesSetupInfo orgFacilitiesSetup = null;
            if (orgFacilitiesSetupDto.OrgFacilitiesSetupId == 0)
            {
                orgFacilitiesSetup = new OrgFacilitiesSetupInfo()
                {
                    OrganizationId = orgFacilitiesSetupDto.OrganizationId,
                    StreetAddress1 = orgFacilitiesSetupDto.StreetAddress1,
                    StreetAddress2 = orgFacilitiesSetupDto.StreetAddress2,
                    PracticeName = orgFacilitiesSetupDto.PracticeName,
                    NPI2 = orgFacilitiesSetupDto.NPI2,
                    Fax = orgFacilitiesSetupDto.Fax,
                    Email = orgFacilitiesSetupDto.Email,
                    CLIAnumber = orgFacilitiesSetupDto.CLIAnumber,
                    Phone = orgFacilitiesSetupDto.Phone,
                    Website = orgFacilitiesSetupDto.Website,
                    PracticeType = orgFacilitiesSetupDto.PracticeType,
                    TaxId = orgFacilitiesSetupDto.TaxId,
                    SecondaryPhone = orgFacilitiesSetupDto.SecondaryPhone,
                    ZipCode = orgFacilitiesSetupDto.ZipCode,
                    State = orgFacilitiesSetupDto.StateId.ToString(),
                    City = orgFacilitiesSetupDto.City,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0,
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = orgFacilitiesSetupDto.IsActive,
                    IsDeleted = orgFacilitiesSetupDto.IsDeleted
                };
                await _dbContext.Set<OrgFacilitiesSetupInfo>().AddAsync(orgFacilitiesSetup);
                await _dbContext.SaveChangesAsync();

                var payToAddress = new OrgFacilitySetupPayToAddress()
                {
                    StreetAddress1 = orgFacilitiesSetupDto.PayToStreetAddress1,
                    StreetAddress2 = orgFacilitiesSetupDto.PayToStreetAddress2,
                    OrgFacilitiesSetupId = orgFacilitiesSetup.OrgFacilitiesSetupId,
                    TimeZone = orgFacilitiesSetupDto.TimeZone,
                    TimeZoneId = orgFacilitiesSetupDto.TimeZoneId,
                    ZipCode = orgFacilitiesSetupDto.PayToZipCode,
                    State = orgFacilitiesSetupDto.PayToStateId.ToString(),
                    City = orgFacilitiesSetupDto.PayToCity,
                };
                await _dbContext.Set<OrgFacilitySetupPayToAddress>().AddAsync(payToAddress);
                await _dbContext.SaveChangesAsync();

                return AppResponse.Success(orgFacilitiesSetupDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                orgFacilitiesSetup = await _dbContext.Set<OrgFacilitiesSetupInfo>()
                    .FirstOrDefaultAsync(x => x.OrgFacilitiesSetupId == orgFacilitiesSetupDto.OrgFacilitiesSetupId);

                if (orgFacilitiesSetupDto.IsDeleted)
                {
                    _dbContext.Set<OrgFacilitiesSetupInfo>().Remove(orgFacilitiesSetup);
                    await _dbContext.SaveChangesAsync();

                    var payToAddress = await _dbContext.Set<OrgFacilitySetupPayToAddress>()
                        .FirstOrDefaultAsync(x => x.OrgFacilitiesSetupId == orgFacilitiesSetup.OrgFacilitiesSetupId);
                    if (payToAddress != null)
                    {
                        _dbContext.Set<OrgFacilitySetupPayToAddress>().Remove(payToAddress);
                        await _dbContext.SaveChangesAsync();
                    }

                    return AppResponse.Success(orgFacilitiesSetupDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
                }

                // Update OrgFacilitiesSetupInfo
                orgFacilitiesSetup.OrganizationId = orgFacilitiesSetupDto.OrganizationId;
                orgFacilitiesSetup.StreetAddress1 = orgFacilitiesSetupDto.StreetAddress1;
                orgFacilitiesSetup.StreetAddress2 = orgFacilitiesSetupDto.StreetAddress2;
                orgFacilitiesSetup.PracticeName = orgFacilitiesSetupDto.PracticeName;
                orgFacilitiesSetup.NPI2 = orgFacilitiesSetupDto.NPI2;
                orgFacilitiesSetup.Fax = orgFacilitiesSetupDto.Fax;
                orgFacilitiesSetup.Email = orgFacilitiesSetupDto.Email;
                orgFacilitiesSetup.CLIAnumber = orgFacilitiesSetupDto.CLIAnumber;
                orgFacilitiesSetup.Phone = orgFacilitiesSetupDto.Phone;
                orgFacilitiesSetup.Website = orgFacilitiesSetupDto.Website;
                orgFacilitiesSetup.PracticeType = orgFacilitiesSetupDto.PracticeType;
                orgFacilitiesSetup.TaxId = orgFacilitiesSetupDto.TaxId;
                orgFacilitiesSetup.SecondaryPhone = orgFacilitiesSetupDto.SecondaryPhone;
                orgFacilitiesSetup.ZipCode = orgFacilitiesSetupDto.ZipCode;
                orgFacilitiesSetup.State = orgFacilitiesSetupDto.StateId.ToString();
                orgFacilitiesSetup.City = orgFacilitiesSetupDto.City;
                orgFacilitiesSetup.IsActive = orgFacilitiesSetupDto.IsActive;
                orgFacilitiesSetup.IsDeleted = orgFacilitiesSetupDto.IsDeleted;

                // Update OrgFacilitySetupPayToAddress
                var existingPayToAddress = await _dbContext.Set<OrgFacilitySetupPayToAddress>()
                    .FirstOrDefaultAsync(x => x.OrgFacilitiesSetupId == orgFacilitiesSetup.OrgFacilitiesSetupId);

                if (existingPayToAddress != null)
                {
                    existingPayToAddress.StreetAddress1 = orgFacilitiesSetupDto.PayToStreetAddress1;
                    existingPayToAddress.StreetAddress2 = orgFacilitiesSetupDto.PayToStreetAddress2;
                    existingPayToAddress.TimeZone = orgFacilitiesSetupDto.TimeZone;
                    existingPayToAddress.TimeZoneId = orgFacilitiesSetupDto.TimeZoneId;
                    existingPayToAddress.ZipCode = orgFacilitiesSetupDto.PayToZipCode;
                    existingPayToAddress.State = orgFacilitiesSetupDto.PayToStateId.ToString();
                    existingPayToAddress.City = orgFacilitiesSetupDto.PayToCity;
                }
                else
                {
                    var newPayToAddress = new OrgFacilitySetupPayToAddress()
                    {
                        StreetAddress1 = orgFacilitiesSetupDto.PayToStreetAddress1,
                        StreetAddress2 = orgFacilitiesSetupDto.PayToStreetAddress2,
                        OrgFacilitiesSetupId = orgFacilitiesSetup.OrgFacilitiesSetupId,
                        TimeZone = orgFacilitiesSetupDto.TimeZone,
                        TimeZoneId = orgFacilitiesSetupDto.TimeZoneId,
                        ZipCode = orgFacilitiesSetupDto.PayToZipCode,
                        State = orgFacilitiesSetupDto.PayToStateId.ToString(),
                        City = orgFacilitiesSetupDto.PayToCity,
                    };
                    await _dbContext.Set<OrgFacilitySetupPayToAddress>().AddAsync(newPayToAddress);
                }

                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(orgFacilitiesSetupDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<OrgFacilitiesSetupResponseDto>> GetAllOrgFacilitiesSetupList(PageFilterDto filter, int OrgId)
        {
            var dbList = await _dbContext.Set<OrgFacilitiesSetupInfo>().Where(x => x.OrganizationId == OrgId).ToListAsync();
            var recordCount = dbList.Count;

            var paggedList = filter
                .GetPagedRecords(dbList.OrderByDescending(x => x.CreatedOn))
                .Select(x => x.Adapt<OrgFacilitiesSetupResponseDto>())
                .ToList();

            return filter.GetPage(paggedList, recordCount);
        }
        public async Task<AppResponse<OrgFacilitiesSetupResponseDto>> GetOrgFacilitiesSetupById(int organizationId)
        {
            var orgFacilitiesSetup = await _dbContext.Set<OrgFacilitiesSetupInfo>().FirstOrDefaultAsync(x => x.OrganizationId == organizationId);

            if (orgFacilitiesSetup == null || !orgFacilitiesSetup.IsActive || orgFacilitiesSetup.IsDeleted)
            {
                return AppResponse.Fail<OrgFacilitiesSetupResponseDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var payToAddress = await _dbContext.Set<OrgFacilitySetupPayToAddress>().FirstOrDefaultAsync(x => x.OrgFacilitiesSetupId == orgFacilitiesSetup.OrgFacilitiesSetupId);

            var orgFacilitiesSetupDto = orgFacilitiesSetup.Adapt<OrgFacilitiesSetupResponseDto>();
            if (payToAddress != null)
            {
                orgFacilitiesSetupDto.PayToAddressId = payToAddress.PayToAddressId;
                orgFacilitiesSetupDto.PayToStreetAddress1 = payToAddress.StreetAddress1;
                orgFacilitiesSetupDto.PayToStreetAddress2 = payToAddress.StreetAddress2;
                orgFacilitiesSetupDto.PayToZipCode = payToAddress.ZipCode;
                orgFacilitiesSetupDto.PayToState = payToAddress.State;
                orgFacilitiesSetupDto.PayToCity = payToAddress.City;
                orgFacilitiesSetupDto.TimeZone = payToAddress.TimeZone;
                orgFacilitiesSetupDto.TimeZoneId = payToAddress.TimeZoneId;
            }

            return AppResponse.Success(orgFacilitiesSetupDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<OrgFacilitySetupLocationDto>> AddUpdateDeleteOrgFacilitiesSetupLocations(OrgFacilitySetupLocationDto locationDto)
        {
            OrgFacilitySetupLocations locations = null;
            if (locationDto.IsDeleted == true)
            {
                locations = await _dbContext.Set<OrgFacilitySetupLocations>()
                    .FirstOrDefaultAsync(x => x.OrgFacilitySetupLocationsId == locationDto.OrgFacilitySetupLocationsId);

                if (locations == null)
                {
                    return AppResponse.Fail<OrgFacilitySetupLocationDto>(
                        locationDto, "Record not found.", HttpStatusCodes.NotFound);
                }

                _dbContext.Set<OrgFacilitySetupLocations>().Remove(locations);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(locationDto, CommonMessageTemplates.DeletedSuccessfully, HttpStatusCodes.OK);
            }

            bool isDuplicate = await _dbContext.Set<OrgFacilitySetupLocations>()
                .AnyAsync(x => x.LocationName == locationDto.LocationName &&
                               x.OrgFacilitySetupLocationsId != locationDto.OrgFacilitySetupLocationsId &&
                               x.IsActive && !x.IsDeleted);

            if (isDuplicate)
            {
                return AppResponse.Fail<OrgFacilitySetupLocationDto>(
                    locationDto,
                    "Location name already exists. Please choose a different name.",
                    HttpStatusCodes.BadRequest
                );
            }

            if (locationDto.OrgFacilitySetupLocationsId == 0)
            {
                locations = new OrgFacilitySetupLocations()
                {
                    OrganizationId = locationDto.OrganizationId,
                    StreetAddress1 = locationDto.StreetAddress1,
                    StreetAddress2 = locationDto.StreetAddress2,
                    Website = locationDto.Website,
                    LocationName = locationDto.LocationName,
                    OrgFacilitiesSetupId = locationDto.OrgFacilitiesSetupId,
                    TimeZone = locationDto.TimeZone,
                    TimeZoneId = locationDto.TimeZoneId,
                    ZipCode = locationDto.ZipCode,
                    State = locationDto.StateId.ToString(),
                    City = locationDto.City,
                    Npi2 = locationDto.Npi2,
                    CliANumber = locationDto.CliANumber,
                    TaxId = locationDto.TaxId,
                    SecondaryPhone = locationDto.SecondaryPhone,
                    Email = locationDto.Email,
                    Fax = locationDto.Fax,
                    Phone = locationDto.Phone,
                    PayToCity = locationDto.PayToCity,
                    PayToState = locationDto.PayToStateId.ToString(),
                    PayToStreetAddress1 = locationDto.PayToStreetAddress1,
                    PayToStreetAddress2 = locationDto.PayToStreetAddress2,
                    PayToZipCode = locationDto.PayToZipCode,
                    StartTime = locationDto.StartTime,
                    EndTime = locationDto.EndTime,
                    CreatedOn = DateTime.Now,
                    CreatedBy = 0, // Assuming current user ID here
                    CreatedIpAddress = _currentUserService.IpAddress,
                    IsActive = locationDto.IsActive,
                    IsDeleted = locationDto.IsDeleted
                };

                await _dbContext.Set<OrgFacilitySetupLocations>().AddAsync(locations);
                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(locationDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
            }
            else
            {
                locations = await _dbContext.Set<OrgFacilitySetupLocations>()
                    .FirstOrDefaultAsync(x => x.OrgFacilitySetupLocationsId == locationDto.OrgFacilitySetupLocationsId);

                if (locations == null)
                {
                    return AppResponse.Fail<OrgFacilitySetupLocationDto>(
                        locationDto, "Record not found.", HttpStatusCodes.NotFound);
                }

                locations.OrganizationId = locationDto.OrganizationId;
                locations.StreetAddress1 = locationDto.StreetAddress1;
                locations.StreetAddress2 = locationDto.StreetAddress2;
                locations.Website = locationDto.Website;
                locations.LocationName = locationDto.LocationName;
                locations.OrgFacilitiesSetupId = locationDto.OrgFacilitiesSetupId;
                locations.TimeZone = locationDto.TimeZone;
                locations.TimeZoneId = locationDto.TimeZoneId;
                locations.ZipCode = locationDto.ZipCode;
                locations.State = locationDto.StateId.ToString();
                locations.City = locationDto.City;
                locations.Npi2 = locationDto.Npi2;
                locations.CliANumber = locationDto.CliANumber;
                locations.TaxId = locationDto.TaxId;
                locations.SecondaryPhone = locationDto.SecondaryPhone;
                locations.Email = locationDto.Email;
                locations.Fax = locationDto.Fax;
                locations.Phone = locationDto.Phone;
                locations.PayToCity = locationDto.PayToCity;
                locations.PayToState = locationDto.PayToStateId.ToString();
                locations.PayToStreetAddress1 = locationDto.PayToStreetAddress1;
                locations.PayToStreetAddress2 = locationDto.PayToStreetAddress2;
                locations.PayToZipCode = locationDto.PayToZipCode;
                locations.StartTime = locationDto.StartTime;
                locations.EndTime = locationDto.EndTime;
                locations.IsActive = locationDto.IsActive;
                locations.IsDeleted = locationDto.IsDeleted;

                await _dbContext.SaveChangesAsync();
                return AppResponse.Success(locationDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
            }
        }

        public async Task<PagedResultDto<OrgFacilitiesSetupLocationsResponseDto>> GetAllOrgFacilitiesSetupLocationsList(PageFilterDto request, int OrgId)
        {
            var dbList = await _dbContext.Set<OrgFacilitySetupLocations>().Where(x => x.OrganizationId == OrgId).ToListAsync();
            var recordCount = dbList.Count;

            var paggedList = request
                .GetPagedRecords(dbList.OrderByDescending(x => x.CreatedOn))
                .Select(x => x.Adapt<OrgFacilitiesSetupLocationsResponseDto>())
            .ToList();

            return request.GetPage(paggedList, recordCount);
        }

        public async Task<PagedResultDto<OrgFacilitiesSetupLocationsResponseDto>> GetAllOrgLocationsList()
        {
            var result = await _dbContext.Set<OrgFacilitySetupLocations>().AsNoTracking().Where(x => x.OrganizationId == _currentUserService.OrganizationId && x.IsActive && !x.IsDeleted).Select(data => new OrgFacilitiesSetupLocationsResponseDto()
            {
                LocationName = data.LocationName,
                OrgFacilitySetupLocationsId = data.OrgFacilitySetupLocationsId,
            }).ToListAsync();

            return new PagedResultDto<OrgFacilitiesSetupLocationsResponseDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };
        }

        public async Task<AppResponse<OrgFacilitiesSetupLocationsResponseDto>> GetOrgFacilitiesSetupLocationById(int OrgFacilitySetupLocationsId)
        {
            var agencyFacilitiesSetupLocations = await _dbContext.Set<OrgFacilitySetupLocations>().FirstOrDefaultAsync
                    (x => x.OrgFacilitySetupLocationsId == OrgFacilitySetupLocationsId);

            if (agencyFacilitiesSetupLocations == null || agencyFacilitiesSetupLocations.IsDeleted)
            {
                return AppResponse.Fail<OrgFacilitiesSetupLocationsResponseDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
            }

            var agencyFacilitiesSetupLocationsDto = agencyFacilitiesSetupLocations.Adapt<OrgFacilitiesSetupLocationsResponseDto>();

            return AppResponse.Success(agencyFacilitiesSetupLocationsDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
        }
        public async Task<AppResponse<List<OrgFacilitiesAddressListDto>>> GetOrgFacilitiesAddressList(int organizationId)
        {
            var dbList = await _dbContext.Set<OrgFacilitySetupLocations>()
                             .Where(x => x.OrganizationId == organizationId && x.IsActive == true)
                             .ToListAsync();

            var data = dbList.Select(x => x.Adapt<OrgFacilitiesAddressListDto>()).ToList();


            return AppResponse.Success(data, CommonMessageTemplates.Found, HttpStatusCodes.OK);

        }

        public async Task<AppResponse<string>> SetActiveInactiveLocation(SetActiveInactiveLocation request)
        {
            var data = _dbContext.Set<OrgFacilitySetupLocations>().Where(x => x.OrgFacilitySetupLocationsId == request.OrgFacilitySetupLocationsId && x.OrganizationId == _currentUserService.OrganizationId).FirstOrDefault();
            if (data != null)
            {
                data.IsActive = request.IsActive;
                _dbContext.Set<OrgFacilitySetupLocations>().Update(data);
                await _dbContext.SaveChangesAsync();

                if (request.IsActive)
                {
                    return AppResponse.Success("", $"Location {CommonMessageTemplates.ActivatedSuccessfully}", HttpStatusCodes.OK);

                }
                else
                {
                    return AppResponse.Success("", $"Location {CommonMessageTemplates.DeactivatedSuccessfully}", HttpStatusCodes.OK);

                }
            }
            else
            {
                return AppResponse.Fail("", $"Location {CommonMessageTemplates.NotFound}", HttpStatusCodes.NoContent);
            }
        }
    }


    /*public async Task<AppResponse<OrgFacilitySetupPayToAddressDto>> AddUpdateOrgFacilitiesSetupPayToAddress(OrgFacilitySetupPayToAddressDto addressDto)
    {
        OrgFacilitySetupPayToAddress address = null;
        if (addressDto.PayToAddressId == 0)
        {
            address = new OrgFacilitySetupPayToAddress()
            {
                StreetAddress1 = addressDto.StreetAddress1,
                StreetAddress2 = addressDto.StreetAddress2,
                OrgFacilitiesSetupId = addressDto.OrgFacilitiesSetupId,
                TimeZone = addressDto.TimeZone,
                TimeZoneId = addressDto.TimeZoneId,
                ZipCode = addressDto.ZipCode,
                State = addressDto.State.ToString(),
                City = addressDto.City,
                CreatedOn = DateTime.Now,
                CreatedBy = 0,
                CreatedIpAddress = _currentUserService.IpAddress,
                IsActive = addressDto.IsActive,
                IsDeleted = addressDto.IsDeleted
            };
            await _dbContext.Set<OrgFacilitySetupPayToAddress>().AddAsync(address);
            await _dbContext.SaveChangesAsync();
            return AppResponse.Success(addressDto, CommonMessageTemplates.AddedSuccessfully, HttpStatusCodes.OK);
        }
        else
        {
            address = await _dbContext.Set<OrgFacilitySetupPayToAddress>().FirstOrDefaultAsync
                (x => x.PayToAddressId == addressDto.PayToAddressId);

            address.StreetAddress1 = addressDto.StreetAddress1;
            address.StreetAddress2 = addressDto.StreetAddress2;
            address.TimeZone = addressDto.TimeZone;
            address.TimeZoneId = addressDto.TimeZoneId;
            address.ZipCode = addressDto.ZipCode;
            address.State = addressDto.State.ToString();
            address.City = addressDto.City;
            address.IsActive = addressDto.IsActive;
            address.IsDeleted = addressDto.IsDeleted;

            await _dbContext.SaveChangesAsync();
            return AppResponse.Success(addressDto, CommonMessageTemplates.UpdatedSuccessfully, HttpStatusCodes.OK);
        }
    }*/
    /*public async Task<AppResponse<OrgFacilitySetupPayToAddressDto>> GetOrgFacilitiesSetupPayToAddressById(int? PayToAddressId)
    {
        var orgFacilitiesSetupAddress = await _dbContext.Set<OrgFacilitySetupPayToAddress>().FirstOrDefaultAsync
                (x => x.PayToAddressId == PayToAddressId);

        if (orgFacilitiesSetupAddress == null || !orgFacilitiesSetupAddress.IsActive || orgFacilitiesSetupAddress.IsDeleted)
        {
            return AppResponse.Fail<OrgFacilitySetupPayToAddressDto>(null, CommonMessageTemplates.NotFound, HttpStatusCodes.NoContent);
        }

        var orgFacilitiesSetupAddressDto = orgFacilitiesSetupAddress.Adapt<OrgFacilitySetupPayToAddressDto>();

        return AppResponse.Success(orgFacilitiesSetupAddressDto, CommonMessageTemplates.Found, HttpStatusCodes.OK);
    }*/
}
