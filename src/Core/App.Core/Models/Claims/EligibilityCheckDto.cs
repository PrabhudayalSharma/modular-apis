using System;

namespace App.Core.Models.Claims
{
    public class EligibilityCheckDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsEligible { get; set; }
    }
}
