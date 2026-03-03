using System;

namespace App.Core.Models.Claims
{
    public class PaperClaimRequestDto
    {
        public int AppointmentId { get; set; }
        public int ClaimId { get; set; }
        public DateTime DOS { get; set; }
        public int PatientId { get; set; }
    }
}
