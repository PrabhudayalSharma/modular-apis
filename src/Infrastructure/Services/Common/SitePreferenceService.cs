using App.Common.Constants;
using App.Common.Interfaces;
using App.Common.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Infrastructure.Services.Common
{
    internal sealed class SitePreferenceService : ISitePreferenceService
    {
        private readonly IDapperContext _dapperContext;
        private readonly ICurrentUserService _currentUserService;

        public SitePreferenceService(IDapperContext dapperContext, ICurrentUserService currentUserService)
        {
            _dapperContext = dapperContext;
            _currentUserService = currentUserService;
        }

        public List<SitePreferenceDto> GetPreferences(params SitePreferenceOptions[] preferenceKeys)
        {
            if (_currentUserService.OrganizationId > 0
                    || !string.IsNullOrWhiteSpace(_currentUserService.SubDomain))
            {
                using var connection = _dapperContext.CreateOrganizationConnection();

                return GetPreferences(connection, DapperConstants.usp_MstGetOrganizationPreferences, _currentUserService.OrganizationId, preferenceKeys);
            }

            using var masterConnection = _dapperContext.CreateMasterConnection();

            return GetPreferences(masterConnection, DapperMasterConstants.usp_MstGetMasterPreferences, 0, preferenceKeys);
        }

        public List<SitePreferenceDto> GetPreferences(string preferenceKeys)
        {
            var allKeys = Enum.GetNames(typeof(SitePreferenceOptions))
            .ToList();

            var keys = (preferenceKeys ?? string.Empty)
                .Trim()
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Where(x => allKeys.Any(y => string.Equals(x, y, StringComparison.InvariantCultureIgnoreCase)))
                .Select(x => Enum.Parse<SitePreferenceOptions>(x))
                .ToArray();

            return GetPreferences(keys);
        }

        public string GetPreferenceValue(SitePreferenceOptions options)
        {
            var result = GetPreferences(options)
                .FirstOrDefault();

            return result?.Value ?? string.Empty;
        }

        public TResult GetPreferenceObject<TResult>(SitePreferenceOptions options) where TResult : class
        {
            var result = GetPreferences(options);

            if (result == null || result.Count == 0)
                return null;

            var obj = Activator.CreateInstance<TResult>();
            var props = typeof(TResult).GetProperties();

            foreach (var prop in props)
            {
                var value = result
                    .FirstOrDefault(x => string.Equals(x.Key, prop.Name, StringComparison.InvariantCultureIgnoreCase));

                if (value != null)
                    prop.SetValue(obj, value.Value);
            }

            return obj;
        }

        public int UpdatePreference(SitePreferenceDto model)
        {
            if (_currentUserService.OrganizationId > 0
                    || !string.IsNullOrWhiteSpace(_currentUserService.SubDomain))
            {
                using var connection = _dapperContext.CreateOrganizationConnection();

                return UpdatePreference(connection, DapperConstants.usp_mstUpdateOrganizationPreference, model, _currentUserService.OrganizationId, _currentUserService.UserId);
            }

            using var masterConnection = _dapperContext.CreateMasterConnection();

            return UpdatePreference(masterConnection, DapperMasterConstants.usp_mstUpdateMasterPreference, model, 0, _currentUserService.UserId);
        }

        public List<SitePreferenceDto> GetPreferencesByOrganizationId(int organizationId, params SitePreferenceOptions[] preferenceKeys)
        {
            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(organizationId);
            return GetPreferences(connection, DapperConstants.usp_MstGetOrganizationPreferences, organizationId, preferenceKeys);
        }

        public List<SitePreferenceDto> GetPreferencesByOrganizationId(int organizationId, string preferenceKeys)
        {
            var allKeys = Enum.GetNames(typeof(SitePreferenceOptions))
            .ToList();

            var keys = (preferenceKeys ?? string.Empty)
                .Trim()
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Where(x => allKeys.Any(y => string.Equals(x, y, StringComparison.InvariantCultureIgnoreCase)))
                .Select(x => Enum.Parse<SitePreferenceOptions>(x))
                .ToArray();

            return GetPreferencesByOrganizationId(organizationId, keys);
        }

        public string GetPreferenceValueByOrganizationId(int organizationId, SitePreferenceOptions options)
        {
            var result = GetPreferencesByOrganizationId(organizationId, options)
               .FirstOrDefault();

            return result?.Value ?? string.Empty;
        }

        public TResult GetPreferenceObjectByOrganizationId<TResult>(int organizationId, SitePreferenceOptions options) where TResult : class
        {
            var result = GetPreferencesByOrganizationId(organizationId, options);

            if (result == null || result.Count == 0)
                return null;

            var obj = Activator.CreateInstance<TResult>();
            var props = typeof(TResult).GetProperties();

            foreach (var prop in props)
            {
                var value = result
                    .FirstOrDefault(x => string.Equals(x.Key, prop.Name, StringComparison.InvariantCultureIgnoreCase));

                if (value != null)
                    prop.SetValue(obj, value.Value);
            }

            return obj;
        }

        public int UpdatePreferenceByOrganizationId(int organizationId, SitePreferenceDto model)
        {
            using var connection = _dapperContext.CreateOrganizationConnectionByOrganizationId(organizationId);
            return UpdatePreference(connection, DapperConstants.usp_mstUpdateOrganizationPreference, model, organizationId, _currentUserService.UserId);
        }

        private static List<SitePreferenceDto> GetPreferences(IDbConnection connection, string procedureName, int organizationId, params SitePreferenceOptions[] preferenceKeys)
        {
            var dbParams = new
            {
                keys = string.Join(',', preferenceKeys.Select(x => x.ToString())),
                organizationId = organizationId,
            };

            var result = connection.Query<SitePreferenceDto>
            (
                procedureName,
                dbParams,
                commandType: CommandType.StoredProcedure
            ).AsList();

            return result;
        }

        private static int UpdatePreference(IDbConnection connection, string procedureName, SitePreferenceDto model, int organizationId, int userId)
        {
            var dbParams = new
            {
                SiteKey = model.SiteKey,
                Key = model.Key,
                Value = model.Value,
                UserId = userId,
                organizationId = organizationId,
            };

            var result = connection.Execute
            (
                procedureName,
                dbParams,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}
