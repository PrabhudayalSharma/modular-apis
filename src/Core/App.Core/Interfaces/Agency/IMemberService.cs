using App.Common.Models;
using App.Core.Models.Agency;
using System.Threading.Tasks;


namespace App.Core.Interfaces.Agency
{
    public interface IMemberService
    {
        Task<AppResponse<MemberDto>> AddUpdateMember(MemberDto memberDto);
        Task<PagedResultDto<MemberDetailsDto>> GetAllMemberDetails(MemberListRequestDto request);
        Task<AppResponse<MemberProfileResponseDto>> GetMemberDetailsById(int agencyMemberUserId);
        Task<AppResponse<string?>> DeleteMember(MemberRequestDto request);
        Task<AppResponse<string>> SetActiveIactive(SetActiveIactiveAgencyDto request);
        Task<AppResponse<string>> HasPortalAccess(HasPortalAccessDto request);
        Task<PagedResultDto<OrgMemberListDto>> GetOrgMemberList(OrgMemberListRequestDto request);
        //Task<AppResponse<MemberProfileDetailsDto>> GetMemberProfileDetailsById(int agencyMemberUserId);
        //Task<AppResponse<ClinicalStaffDetailsDto>> GetClinicalStaffDetailsById(int agencyMemberId);
        Task<AppResponse<ProviderSignature>> GetProviderSigneture(int ProviderId);
        Task<AppResponse<string>> HasAgencyAccess(HasAgencyAccessDto request);
        Task<string> GetImageData(string filename, int userId);
    }


}
