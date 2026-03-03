using App.Common.Models;
using App.Core.Models.Patient.PreviousPsychotropicMedication;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IPreviousPsychotropicMedicationService
    {
        public Task<AppResponse<string>> AddUpdatePreviousPsychotropicMedication(PreviousPsychotropicMedicationDto request);
        public Task<AppResponse<PreviousPsychotropicMedicationDto>> GetPreviousPsychotropicMedicationById(int ClientId);
    }
}
