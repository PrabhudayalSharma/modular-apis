namespace App.Core.Models.SuperAdmin
{
    public class MasterAddressDto
    {
        public string Name { get; set; }
        public string Code { get; set; } = string.Empty;
        public int CityId { get; set; } = 0;
        public int StateId { get; set; } = 0;
        public int CountryId { get; set; } = 0;
    }
}
