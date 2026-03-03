using App.Common.Models;
using App.Core.Models.Patient.FamilyPsychiatricHistory;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IFamilyPsychiatricHistoryService
    {
        public Task<AppResponse<string>> AddUpdateFamilyPsychiatricHistory(FamilyPsychiatricHistoryDto request);
        public Task<AppResponse<FamilyPsychiatricHistoryDto>> GetFamilyPsychiatricHistoryById(int ClientId);
    }
}
