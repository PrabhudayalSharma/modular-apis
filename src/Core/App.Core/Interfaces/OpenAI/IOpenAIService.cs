using App.Core.Models.OpenAI;
using System.Threading.Tasks;

namespace App.Core.Interfaces.OpenAI
{
    public interface IOpenAIService
    {
        Task<OpenAIMessageDto> GetMessage(string summary);
    }
}
