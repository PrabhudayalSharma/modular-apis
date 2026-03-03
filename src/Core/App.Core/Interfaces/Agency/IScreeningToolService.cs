using App.Common.Models;
using App.Core.Models.Agency.ScreeningTools;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IScreeningToolService
    {
        Task<AppResponse<string>> AssignScreeningTool(ScreeningToolDto request);
        Task<AppResponse<List<GetQuestionsResponse>>> GetQuestionByTypeId(int TypeId);
        Task<AppResponse<List<GetAssignedScreeningToolResponse>>> GetAssignedScreeningtoolByTypeId(int ClientId);
        Task<AppResponse<List<GetScreeningToolAnswersResponse>>> GetScreeningtoolById(int ScreeningToolId);
        Task<AppResponse<string>> AddUpdateScreeningAnswer(ScreeningAnswerDto screeningAnswerDto);
        Task<PagedResultDto<GetCompletedScreeningToolResponse>> GetCompletedScreeningtoolByTypeId(ScreeningToolFlterDto ScreeningToolFlterDto);
    }
}
