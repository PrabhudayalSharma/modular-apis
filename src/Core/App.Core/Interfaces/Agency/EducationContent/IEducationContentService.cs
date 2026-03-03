using App.Common.Models;
using App.Core.Models.Agency.EducationContent;
using System.Threading.Tasks;


namespace App.Core.Interfaces.Agency.EducationContent
{
    public interface IEducationContentService
    {
        Task<AppResponse<EducationContentRequestDto>> AddUpdateEducationContent(EducationContentRequestDto request);
        Task<PagedResultDto<EducationContentResponseDto>> GetEducationContentList(EducationContentListRequestDto request);
        Task<PagedResultDto<EducationContentResponseDto>> GetEducationContentListByLogInId(EducationContentListRequestDto request);
        Task<AppResponse<EducationContentResponseDto>> GetEducationContentDetailsById(int contentId);
    }
}
