using App.Common.Attributes;
using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency;
using Dapper;
using Domain.Entities.Organization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services.Agency
{
    [TransientService]
    public class ModuleScreenActionService : IModuleScreenActionService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;
        private readonly IAppOrganizationDbContext _organizationdbContext;
        public ModuleScreenActionService(IDapperContext dapperContext, ICurrentUserService currentUserService, IAppOrganizationDbContext organizationdbContext)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
            _organizationdbContext = organizationdbContext;
        }
        public async Task<PagedResultDto<MasterScreenPermissionDto>> GetModuleScreenActionList(ModuleScreenActionRequestDto requestDto)
        {
            var dbParams = new
            {
                Roleid = requestDto.Roleid,
                IsChkPermission = requestDto.IsChkPermission,
                UserId = _currentUserService.UserId,
                OrganizationId = _currentUserService.OrganizationId,
                IsList = requestDto.IsList,
            };

            using var connection = _dapperContext.CreateOrganizationConnection();

            var result = (
                await connection.QueryAsync<MasterScreenPermissionDto>
                (
                    DapperConstants.usp_admGetMenuPermissionList,
                    dbParams,
                    commandType: CommandType.StoredProcedure
                )
            ).AsList<MasterScreenPermissionDto>(); ;

            return new PagedResultDto<MasterScreenPermissionDto> { PageNumber = 1, PageSize = result.Count, Records = result, TotalRecords = result.Count };
        }


        public async Task<AppResponse<string>> AddUpdatePermission(PermissionsRequestDto request)
        {
            List<Permissions> dbPermissionsInsertList = new List<Permissions>();
            List<Permissions> dbPermissionsUpdateList = new List<Permissions>();
            List<int> PermissionsIds = new List<int>();

            request.Permissions.ForEach(a => { if (a.PermissionId > 0) PermissionsIds.Add(a.PermissionId); });
            dbPermissionsUpdateList = _organizationdbContext.Set<Permissions>().AsNoTracking().Where(a => PermissionsIds.Contains(a.PermissionId)).ToList();
            foreach (var data in request.Permissions)
            {
                if (data.PermissionId > 0)
                {
                    dbPermissionsUpdateList.ForEach(a =>
                    {
                        if (a.PermissionId == data.PermissionId)
                        {
                            a.Permission = data.Permission;
                            a.IsScreenAccess = data.isScreenAccess;
                            a.IsModuleAccess = data.isModuleAccess;
                            a.LastModifiedBy = 0;
                            a.LastModifiedOn = DateTime.UtcNow;
                            a.OrganizationId = _currentUserService.OrganizationId;
                        }
                    });
                }
                else
                {
                    Permissions Permissions = new Permissions();
                    Permissions.ModuleId = data.ModuleId != null ? data.ModuleId : 0;
                    Permissions.ScreenId = data.ScreenId != null ? data.ScreenId : 0;
                    Permissions.ActionId = data.ActionId != null ? data.ActionId : 0;
                    Permissions.RoleId = data.RoleId;
                    Permissions.Permission = data.Permission;
                    Permissions.IsScreenAccess = data.isScreenAccess;
                    Permissions.IsModuleAccess = data.isModuleAccess;
                    // Permissions.Id = data.Id;
                    Permissions.CreatedBy = 0;
                    Permissions.CreatedOn = DateTime.UtcNow;
                    Permissions.IsActive = true;
                    Permissions.IsDeleted = false;
                    Permissions.OrganizationId = _currentUserService.OrganizationId;
                    dbPermissionsInsertList.Add(Permissions);
                }
            }
            if (dbPermissionsInsertList.Count > 0)
                await _organizationdbContext.Set<Permissions>().AddRangeAsync(dbPermissionsInsertList.ToArray());

            if (dbPermissionsUpdateList.Count > 0)
                _organizationdbContext.Set<Permissions>().UpdateRange(dbPermissionsUpdateList.ToArray());

            await _organizationdbContext.SaveChangesAsync();
            return AppResponse.Success("", $"Role Permission {CommonMessageTemplates.AssignedSuccessfully}", HttpStatusCodes.OK);

        }
    }
}
