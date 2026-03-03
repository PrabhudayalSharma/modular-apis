using App.Common.Models;
using App.Core.Models.Patient.MedicalHistory;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IMedicalHistoryService
    {
        public Task<AppResponse<string>> AddUpdateMedicalHistory(MedicalHistoryDto request);
        public Task<AppResponse<MedicalHistoryDto>> GetMedicalHistoryById(int ClientId);
    }
}
