namespace App.Core.Models.Master
{
    public class MasterIllnessAndSymptomsDto
    {
        public int IllnessAndSymptomsId { get; set; }
        public string IllnessType { get; set; }
        public string Symptoms { get; set; }
        public int TotalRecords { get; set; }
    }
}