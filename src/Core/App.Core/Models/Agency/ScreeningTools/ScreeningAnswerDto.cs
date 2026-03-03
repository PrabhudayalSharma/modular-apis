using System.Collections.Generic;

namespace App.Core.Models.Agency.ScreeningTools
{
    public class ScreeningAnswerDto
    {
        public List<ScreeningAnswerListDto> ScreeningAnswerListDto { get; set; }
        public int ClientId { get; set; }
        public int TypeId { get; set; }
        public int ScreeningToolId { get; set; }
        public int Score { get; set; }
        public string? Result { get; set; }
    }
    public class ScreeningAnswerListDto
    {
        public int ScreeningToolAnswerId { get; set; }
        public int QuestionId { get; set; }
        public int Answer { get; set; }
    }
}
