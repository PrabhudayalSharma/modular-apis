using App.Common.Models;
using App.Core.Models.Patient.ReleaseOfInformation;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IReleaseOfInformationService
    {
        Task<AppResponse<string>> AddUpdateReleaseOfInformation(ReleaseOfInformationDto request);
        Task<AppResponse<ReleaseOfInformationDto>> GetReleaseOfInformationById(int ReleaseOfInformationId);
        Task<AppResponse<string>> AssignReleaseOfInformation(AssignReleaseOfInformationDto request);
        Task<PagedResultDto<AssignReleaseOfInformationResponse>> GetReleaseOfInformationByClientId(PageFilterDto filter, int ClientId);
        Task<AppResponse<ReleaseInfoOrganizationDetails>> GetOrganizationEmailNumber(int OrganizationId);

    }
}
