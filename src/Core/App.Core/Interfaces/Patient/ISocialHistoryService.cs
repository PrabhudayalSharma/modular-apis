using App.Common.Models;
using App.Core.Models.Patient.SocialHistory;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface ISocialHistoryService
    {
        public Task<AppResponse<string>> AddUpdateSocialHistory(SocialHistoryDto addSocialHistoryRequestDto);
        public Task<AppResponse<SocialHistoryDto>> GetSocialHistoryById(int ClientId);
    }
}
