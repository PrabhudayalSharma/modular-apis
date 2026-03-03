using System;

namespace App.Core.Models.Agency.Allergy
{
    public class AllergyDto
    {
        public int ProgressNoteAllergyId { get; set; }
        public int ClientId { get; set; }
        public int AssessmentId { get; set; }
        public string AllergyName { get; set; }
        public int AllergyReactionId { get; set; } = 0;
        public int statusId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; }
    }
    public class AllergyActiveDto
    {
        public int ProgressNoteAllergyId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
