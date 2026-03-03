using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Extensions;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Domain.Entities.SuperAdmin;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    [TransientService]
    public class MasterAddressService : IMasterAddressService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IAppMasterDbContext _context;
        private readonly IAppOrganizationDbContext _orgcontext;

        public MasterAddressService(ICurrentUserService currentUserService, IAppMasterDbContext context, IAppOrganizationDbContext orgcontext)
        {
            _currentUserService = currentUserService;
            _context = context;
            _orgcontext = orgcontext;
        }

        public async Task<AppResponse<MasterAddressDto>> AddUpdateCity(MasterAddressDto addressDto)
        {
            var masterCity = new MasterCity
            {
                CityName = addressDto.Name,
                StateID = addressDto.StateId,
                IsActive = true,
                IsDeleted = false,
                CreatedBy = _currentUserService.UserId,
                CreatedOn = DateTime.UtcNow,

            };

            _context.Set<MasterCity>().Add(masterCity);

            await _context.SaveChangesAsync();

            addressDto.CityId = masterCity.CityId;

            return AppResponse.Success(addressDto, $"City {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
        }

        public async Task<AppResponse<MasterAddressDto>> AddUpdateCountry(MasterAddressDto addressDto)
        {
            var masterCountries = new MasterCountries
            {
                CountryName = addressDto.Name,
                IsActive = true,
                IsDeleted = false,
                CreatedBy = _currentUserService.UserId,
                CreatedOn = DateTime.UtcNow,

            };

            _context.Set<MasterCountries>().Add(masterCountries);

            await _context.SaveChangesAsync();

            addressDto.CountryId = masterCountries.CountryID;

            return AppResponse.Success(addressDto, $"Country {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
        }

        public async Task<AppResponse<MasterAddressDto>> AddUpdateState(MasterAddressDto addressDto)
        {
            var masterState = new MasterState
            {
                StateName = addressDto.Name,
                StateShortName = addressDto.Code,
                CountryID = addressDto.CountryId,
                IsActive = true,
                IsDeleted = false,
                CreatedBy = _currentUserService.UserId,
                CreatedOn = DateTime.UtcNow,

            };

            _context.Set<MasterState>().Add(masterState);
            await _context.SaveChangesAsync();

            addressDto.StateId = masterState.StateId;

            return AppResponse.Success(addressDto, $"State {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);
        }



        public async Task<PagedResultDto<MasterAddressDto>> GetAllCityList(SearchFilterDto searchfilter)
        {
            PageFilterDto filter = new PageFilterDto();
            filter.PageNumber = 1;
            filter.PageSize = searchfilter.TopCount;

            var result = (from x in _context.Set<MasterCity>().AsNoTracking()
                          where (x.CityName.StartsWith(searchfilter.SearchText) || String.IsNullOrEmpty(searchfilter.SearchText))
                          && x.IsDeleted == false && x.IsActive == true && (x.StateID == searchfilter.ParentId || searchfilter.ParentId == 0)
                          select new MasterAddressDto { Name = x.CityName, CityId = x.CityId, StateId = (x.StateID ?? 0) }).ToList()
                   ;


            await Task.Delay(0);

            var paggedList = filter
               .GetPagedRecords(result.OrderBy(x => x.Name))
               // .Select(x => x.Adapt<MasterAddressDto>())
               .ToList();

            return filter.GetPage(paggedList, result.Count);
        }

        public async Task<PagedResultDto<MasterAddressDto>> GetAllCountryList(SearchFilterDto searchfilter)
        {
            PageFilterDto filter = new PageFilterDto();
            filter.PageNumber = 1;
            filter.PageSize = searchfilter.TopCount;

            var result = (from x in _context.Set<MasterCountries>().AsNoTracking()
                          where (x.CountryName.StartsWith(searchfilter.SearchText) || String.IsNullOrEmpty(searchfilter.SearchText))
                          && x.IsDeleted == false && x.IsActive == true
                          select new MasterAddressDto { Name = x.CountryName, CountryId = x.CountryID }).ToList()
                       ;

            await Task.Delay(0);
            var paggedList = filter
               .GetPagedRecords(result.OrderBy(x => x.Name))
               // .Select(x => x.Adapt<MasterAddressDto>())
               .ToList();
            return filter.GetPage(paggedList, result.Count);
        }

        public async Task<PagedResultDto<MasterAddressDto>> GetAllStateList(SearchFilterDto searchfilter)
        {
            PageFilterDto filter = new PageFilterDto();
            filter.PageNumber = 1;
            filter.PageSize = searchfilter.TopCount;

            var result = (from x in _context.Set<MasterState>().AsNoTracking()
                          where (x.StateName.StartsWith(searchfilter.SearchText) || String.IsNullOrEmpty(searchfilter.SearchText))
                          && x.IsDeleted == false && x.IsActive == true && (x.CountryID == searchfilter.ParentId || searchfilter.ParentId == 0)
                          select new MasterAddressDto { Name = x.StateName, StateId = x.StateId, Code = x.StateShortName, CountryId = (x.CountryID ?? 0) }).ToList()
                    ;

            await Task.Delay(0);
            var paggedList = filter
               .GetPagedRecords(result.OrderBy(x => x.Name))
               // .Select(x => x.Adapt<MasterAddressDto>())
               .ToList();
            return filter.GetPage(paggedList, result.Count);
        }

        public AppResponse<bool> EmailVerfication(EmailVerificarionDTO emailVerificarion)
        {
            // this function if sending two values for forntend email and otp 
            // the otp will be sent on the email using sandgrid 
            return AppResponse.Success(true, $"State {CommonMessageTemplates.AddedSuccessfully}", HttpStatusCodes.OK);

        }
    }
}
