using App.Common.Constants;
using App.Common.Models;
using System.Collections.Generic;

namespace App.Common.Interfaces
{
    public interface ISitePreferenceService
    {
        List<SitePreferenceDto> GetPreferences(params SitePreferenceOptions[] preferenceKeys);
        List<SitePreferenceDto> GetPreferences(string preferenceKeys);
        string GetPreferenceValue(SitePreferenceOptions options);
        TResult GetPreferenceObject<TResult>(SitePreferenceOptions options) where TResult : class;
        int UpdatePreference(SitePreferenceDto model);
        List<SitePreferenceDto> GetPreferencesByOrganizationId(int organizationId, params SitePreferenceOptions[] preferenceKeys);
        List<SitePreferenceDto> GetPreferencesByOrganizationId(int organizationId, string preferenceKeys);
        string GetPreferenceValueByOrganizationId(int organizationId, SitePreferenceOptions options);
        TResult GetPreferenceObjectByOrganizationId<TResult>(int organizationId, SitePreferenceOptions options) where TResult : class;
        int UpdatePreferenceByOrganizationId(int organizationId, SitePreferenceDto model);
    }
}
