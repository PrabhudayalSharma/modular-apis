using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("EducationalWorkHistory", Schema = "pat")]
    public class EducationalWorkHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EducationalWorkHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string HighestEducation { get; set; } = string.Empty;

        [Required]
        public string CurrentEmployment { get; set; } = string.Empty;

        [Required]
        public string PreviousEmployment { get; set; } = string.Empty;

        [Required]
        public string MilitaryExperience { get; set; } = string.Empty;

        [Required]
        public string AcademicPerformance { get; set; } = string.Empty;

        [Required]
        public string SchoolSocialExperience { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
