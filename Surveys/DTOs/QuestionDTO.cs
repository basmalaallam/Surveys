namespace Surveys.DTOs
{
    public class QuestionDTO
    {
        public int SurveyId { get; set; }
        public int? ScaleId { get; set; }
        public string Text { get; set; }
        public int CategoryId { get; set; }
        public int DisplayOrder { get; set; }
    }
}
