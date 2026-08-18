namespace Surveys.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public int SurveyResponseId { get; set; }
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }
        public SurveyResponse SurveyResponse { get; set; }
        public Question Question { get; set; }
        public RatingOption RatingOption { get; set; }

    }
}
