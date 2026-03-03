using App.Core.Models.Claims;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Claims
{
    public interface IPatientEligibilityCheckService
    {
        Task<EligibityCheckModel> CheckPatientEligibility(EligibilityCheckPatientModel PatientDetails);
    }
}
