using App.Common.Models;
using App.Core.Models.Patient.Consents;
using Domain.Entities.Patient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Patient
{
    public interface IPatientConsentService
    {
        Task<AppResponse<PatientConsentDto>> AddPatientConsents(PatientConsentDto patientConsentDto);
        Task<AppResponse<List<Consents>>> GetAllConsentStatus(int clientId);
        Task<AppResponse<PatientConsentDetailsDto>> GetConsentPatientDetails(int clientid);
        Task<AppResponse<ConsentResponseDto>> GetConsentById(int clientId, int formTypeId);

    }
}
