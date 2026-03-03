namespace App.Core.Models.Master
{
    public class ExaminationTypeDto
    {
        public int ExaminationTypeId { get; set; }
        public int MentalStatusExaminationId { get; set; }
        public string MentalTypeName { get; set; }
        public int TotalRecords { get; set; }
    }
}