namespace App.Core.Models.Patient.PreviousPsychotropicMedication
{
    public class PreviousPsychotropicMedicationDto
    {
        public int PreviousPsychotropicMedicationMasterId { get; set; }
        public int ClientId { get; set; }
        public bool? DeniesPsychotropicMedication { get; set; } = false;
        public CommonAntidepressantsDto? CommonAntidepressantsDto { get; set; }
        public LessCommonAntidepressantsDto? LessCommonAntidepressantsDto { get; set; }
        public MoodStabilizersOrAnticonvulsantsDto? MoodStabilizersOrAnticonvulsantsDto { get; set; }
        public MoodStabilizersAntipsychoticsDto? MoodStabilizersAntipsychoticsDto { get; set; }
        public ADHDOrPsychostimulantsDto? ADHDOrPsychostimulantsDto { get; set; }
        public TranquilizersOrAntiAnxietyAgentsDto? TranquilizersOrAntiAnxietyAgentsDto { get; set; }
        public SedativesDto? SedativesDto { get; set; }
        public CognitiveEnhancersDto? CognitiveEnhancersDto { get; set; }
        public MedicationOrAssistedTreatmentsDto? MedicationOrAssistedTreatmentsDto { get; set; }
        public OtherPreviousPsychotropicMedicationDto? OtherPreviousPsychotropicMedicationDto { get; set; }
    }

    public class CommonAntidepressantsDto
    {
        public int CommonAntidepressantsId { get; set; }
        public bool Celexa { get; set; } = false;
        public bool Cymbalta { get; set; } = false;
        public bool Effexor { get; set; } = false;
        public bool Fetzima { get; set; } = false;
        public bool Lexapro { get; set; } = false;
        public bool Luvox { get; set; } = false;
        public bool Paxil { get; set; } = false;
        public bool Pristiq { get; set; } = false;
        public bool Prozac { get; set; } = false;
        public bool Remeron { get; set; } = false;
        public bool Serzone { get; set; } = false;
        public bool Trintellix { get; set; } = false;
        public bool Viibryd { get; set; } = false;
        public bool Wellbutrin { get; set; } = false;
        public bool Zoloft { get; set; } = false;
    }

    public class LessCommonAntidepressantsDto
    {
        public int LessCommonAntidepressantsId { get; set; }
        public bool Anafranil { get; set; } = false;
        public bool Elavil { get; set; } = false;
        public bool Emsam { get; set; } = false;
        public bool Ludiomil { get; set; } = false;
        public bool Marpan { get; set; } = false;
        public bool Nardi { get; set; } = false;
        public bool Norpramin { get; set; } = false;
        public bool Pamelor { get; set; } = false;
        public bool Parnate { get; set; } = false;
        public bool Spravato { get; set; } = false;
        public bool Sinequan { get; set; } = false;
        public bool Tofranil { get; set; } = false;
    }

    public class MoodStabilizersOrAnticonvulsantsDto
    {
        public int MoodStabilizersOrAnticonvulsantsId { get; set; }
        public bool Depakote { get; set; } = false;
        public bool Lamictal { get; set; } = false;
        public bool Lithium { get; set; } = false;
        public bool Neurontin { get; set; } = false;
        public bool Topamax { get; set; } = false;
        public bool Trileptal { get; set; } = false;
    }

    public class MoodStabilizersAntipsychoticsDto
    {
        public int MoodStabilizersAntipsychoticsId { get; set; }
        public bool Abilify { get; set; } = false;
        public bool Caplyta { get; set; } = false;
        public bool Clozaril { get; set; } = false;
        public bool Fanapt { get; set; } = false;
        public bool Geodon { get; set; } = false;
        public bool Haldol { get; set; } = false;
        public bool Invega { get; set; } = false;
        public bool Latuda { get; set; } = false;
        public bool Loxitane { get; set; } = false;
        public bool Mellaril { get; set; } = false;
        public bool Moban { get; set; } = false;
        public bool Navane { get; set; } = false;
        public bool Prolixin { get; set; } = false;
        public bool Rexulti { get; set; } = false;
        public bool Risperdal { get; set; } = false;
        public bool Saphris { get; set; } = false;
        public bool Seroquel { get; set; } = false;
        public bool Stelazine { get; set; } = false;
        public bool Thorazine { get; set; } = false;
        public bool Trilafon { get; set; } = false;
        public bool Vraylar { get; set; } = false;
        public bool Zyprexa { get; set; } = false;
    }

    public class ADHDOrPsychostimulantsDto
    {
        public int ADHDOrPsychostimulantsId { get; set; }
        public bool Adderall { get; set; } = false;
        public bool ConcertaOrMetadate { get; set; } = false;
        public bool Dexedrine { get; set; } = false;
        public bool Focalin { get; set; } = false;
        public bool IntunivOrTenex { get; set; } = false;
        public bool Nuvigil { get; set; } = false;
        public bool Provigil { get; set; } = false;
        public bool Qelbree { get; set; } = false;
        public bool Ritalin { get; set; } = false;
        public bool Strattera { get; set; } = false;
        public bool Vyvanse { get; set; } = false;
    }

    public class TranquilizersOrAntiAnxietyAgentsDto
    {
        public int TranquilizersOrAntiAnxietyAgentsId { get; set; }
        public bool Ativan { get; set; } = false;
        public bool Buspar { get; set; } = false;
        public bool Catapres { get; set; } = false;
        public bool Halcion { get; set; } = false;
        public bool Inderal { get; set; } = false;
        public bool Klonopin { get; set; } = false;
        public bool Librium { get; set; } = false;
        public bool Serax { get; set; } = false;
        public bool Tenormin { get; set; } = false;
        public bool Tranxene { get; set; } = false;
        public bool Valium { get; set; } = false;
        public bool Vistaril { get; set; } = false;
        public bool Xanax { get; set; } = false;
    }

    public class SedativesDto
    {
        public int SedativesId { get; set; }
        public bool Ambien { get; set; } = false;
        public bool Belsomra { get; set; } = false;
        public bool Dayvigo { get; set; } = false;
        public bool Desyrel { get; set; } = false;
        public bool Lunesta { get; set; } = false;
        public bool Quviviq { get; set; } = false;
        public bool Restoril { get; set; } = false;
        public bool Rozerem { get; set; } = false;
        public bool Sonata { get; set; } = false;
    }

    public class CognitiveEnhancersDto
    {
        public int CognitiveEnhancersId { get; set; }
        public bool Aricept { get; set; } = false;
        public bool Axona { get; set; } = false;
        public bool Exelon { get; set; } = false;
        public bool Namenda { get; set; } = false;
        public bool Razadyne { get; set; } = false;
    }

    public class MedicationOrAssistedTreatmentsDto
    {
        public int MedicationOrAssistedTreatmentsId { get; set; }
        public bool Antabuse { get; set; } = false;
        public bool Campral { get; set; } = false;
        public bool Chantix { get; set; } = false;
        public bool SuboxoneOrSubutex { get; set; } = false;
        public bool Methadose { get; set; } = false;
        public bool VivitrolOrRevia { get; set; } = false;
    }

    public class OtherPreviousPsychotropicMedicationDto
    {
        public int OtherPreviousPsychotropicMedicationId { get; set; }
        public string? OtherOne { get; set; }
        public string? OtherTwo { get; set; }
        public string? OtherThree { get; set; }
    }
}
