namespace App.Core.Models.Master
{
    public class MentalTypeDto
    {
        public int MentalTypeId { get; set; }
        public int? ExaminationTypeId { get; set; }
        public string Name { get; set; }
        public int TotalRecords { get; set; }
    }
}