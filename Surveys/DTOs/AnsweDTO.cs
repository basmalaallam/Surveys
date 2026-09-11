namespace Surveys.DTOs
{
    public class AnswerDTO
    {
        public int SurveyResponseId { get; set; }
        public int QuestionId { get; set; }
        public int? SelectedOptionId { get; set; }
        public string? AnswerText { get; set; }
    }
}