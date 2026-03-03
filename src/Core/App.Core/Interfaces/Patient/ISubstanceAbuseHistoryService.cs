using App.Common.Models;
using App.Core.Models.Patient.SubtanceAbuseHistory;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface ISubstanceAbuseHistoryService
    {
        public Task<AppResponse<string>> AddUpdateSubtanceAbuseHistory(SubtanceAbuseHistoryResponseDto addUpdateSubtanceAbuseHistoryDto);
        public Task<AppResponse<SubtanceAbuseHistoryResponseDto>> GetSubtanceAbuseHistoryById(int ClientId);
    }
}
