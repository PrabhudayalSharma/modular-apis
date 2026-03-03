using App.Common.Attributes;
using App.Core.Interfaces.OpenAI;
using App.Core.Models.OpenAI;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OpenAI
{
    [TransientService]
    public class OpenAIService : IOpenAIService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OpenAIService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<OpenAIMessageDto> GetMessage(string summary)
        {
            try
            {
                using (var httpClient = _httpClientFactory.CreateClient())
                {
                    var stringUrl = "https://api.openai.com/v1/chat/completions";

                    httpClient.BaseAddress = new Uri(stringUrl);
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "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");

                    //Needed to setup the body of the request
                    StringContent data = new StringContent(summary, Encoding.UTF8, "application/json");

                    HttpResponseMessage patientResponse = await httpClient.PostAsync(stringUrl, data);

                    var result = await patientResponse.Content.ReadAsStringAsync();

                    if (!patientResponse.IsSuccessStatusCode)
                        return null;

                    var convertData = JsonConvert
                        .DeserializeObject<OpenAIChatCompletionDto>(result);

                    return convertData.Choices[0].Message;
                }
            }
            catch (Exception ex)
            {
                return new OpenAIMessageDto
                {
                    Content = ex.Message
                };
            }
        }
    }
}
