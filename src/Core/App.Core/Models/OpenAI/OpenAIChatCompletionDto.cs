using System.Collections.Generic;

namespace App.Core.Models.OpenAI
{
    public class OpenAIChatCompletionDto
    {
        public string Model { get; set; }
        public List<OpenAIChoiceDto> Choices { get; set; }
    }
}
