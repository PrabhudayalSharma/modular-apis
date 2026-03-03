using System;

namespace App.Core.Models.Claims
{
    public class ClaimEncountersModel
    {
        //public int Id { get; set; }
        public int PatientEncounterId { get; set; }

        public DateTime DOS { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string AppointmentType { get; set; }
    }
}
