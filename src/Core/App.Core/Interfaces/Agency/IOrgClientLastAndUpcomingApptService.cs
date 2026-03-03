using App.Common.Models;
using App.Core.Models.Agency.Appointment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Agency
{
    public interface IOrgClientLastAndUpcomingApptService
    {
        Task<AppResponse<List<LastAndUpcomingApptDto>>> GetClientLastAndUpcomingAppointments(int clientId, int organizationId);
    }
}
