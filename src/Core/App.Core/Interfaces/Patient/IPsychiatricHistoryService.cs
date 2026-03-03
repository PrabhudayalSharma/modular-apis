using App.Common.Models;
using App.Core.Models.Patient.PsychiatricHistory;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IPsychiatricHistoryService
    {
        public Task<AppResponse<string>> AddUpdatePsychiatricHistory(AddUpdatePsychiatricHistoryDto request);
        public Task<AppResponse<PsychiatricHistoryResponseDto>> GetPsychiatricHistoryById(int ClientId);

    }
}
