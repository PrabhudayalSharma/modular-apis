using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("FamilyPsychiatricHistory", Schema = "pat")]
    public class FamilyPsychiatricHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FamilyPsychiatricHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public bool CheckMentalHealthConcerns { get; set; }
        public string DepressionFamilyMember { get; set; }
        public string DepressionComments { get; set; }
        public string BipolarFamilyMember { get; set; }
        public string BipolarComments { get; set; }
        public string PosttraumaticFamilyMember { get; set; }
        public string PosttraumaticComments { get; set; }
        public string PanicAttacksFamilyMember { get; set; }
        public string PanicAttacksComments { get; set; }
        public string SchizophreniaFamilyMember { get; set; }
        public string SchizophreniaComments { get; set; }
        public string SubstanceAbuseFamilyMember { get; set; }
        public string SubstanceAbuseComments { get; set; }
        public string EatingDisorderFamilyMember { get; set; }
        public string EatingDisorderComments { get; set; }
        public string AutismFamilyMember { get; set; }
        public string AutismComments { get; set; }
        public string SuicideFamilyMember { get; set; }
        public string SuicideComments { get; set; }
        public string OtherFamilyMember { get; set; }
        public string OtherComments { get; set; }
        public string NarrativeSummary { get; set; }

        [Required]
        public string ExtendedBiologicalRelatives { get; set; } = string.Empty;

        [Required]
        public string ImmediateBiologicalRelatives { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
