using System;

namespace App.Core.Models.Agency.Medication
{
    public class MedicationDto
    {
        public int ProgressNoteMedicationId { get; set; }
        public int ClientId { get; set; }
        public string MedicineName { get; set; }
        public string MedicineStrength { get; set; }
        public string Directions { get; set; }
        public DateTime LastOrderDate { get; set; }
        public int Quantity { get; set; }
        public int Refills { get; set; }
        public int StatusId { get; set; }
        public int PharmacyId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
