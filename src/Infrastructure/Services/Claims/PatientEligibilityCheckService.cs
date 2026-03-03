using App.Common.Attributes;
using App.Core.Interfaces.Claims;
using App.Core.Models.Claims;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Infrastructure.Services.Claims
{
    [TransientService]
    public class PatientEligibilityCheckService : IPatientEligibilityCheckService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PatientEligibilityCheckService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<EligibityCheckModel> CheckPatientEligibility(EligibilityCheckPatientModel details)
        {
            using var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Add("Accept", "application/json");

            var postData = new List<KeyValuePair<string, string>>
            {
                new("AccountKey", details.AccountKey),
                new("ins_name_l", details.LastName),
                new("ins_name_f", details.FirstName),
                new("payerid", details.CarrierPayerID),
                new("pat_rel", "18"),
                new("fdos", DateTime.UtcNow.ToString("yyyyMMdd")),
                new("prov_npi", details.NPI),
                new("prov_name_l", details.ProviderLastName),
                new("prov_name_f", details.ProviderFirstName),
                //new KeyValuePair<string, string>("service_code", "30"),
                new("ins_number", details.GroupOrPolicyNo),
            };

            var eligibilityrequest = await client
                .PostAsync("https://www.claim.md/services/eligdata/", new FormUrlEncodedContent(postData));

            var response = await eligibilityrequest.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<EligibityCheckModel>(response);
        }
    }
}
