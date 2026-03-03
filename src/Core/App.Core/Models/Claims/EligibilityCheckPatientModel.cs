namespace App.Core.Models.Claims
{
    public class EligibilityCheckPatientModel
    {
        public string AccountKey { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string CarrierPayerID { get; set; }
        public string PatRel { get; set; }
        public string Fdos { get; set; }
        public string NPI { get; set; }
        public string ProviderLastName { get; set; }
        public string ProviderFirstName { get; set; }
        // Add more properties as needed

        public string GroupOrPolicyNo { get; set; }
    }
}
