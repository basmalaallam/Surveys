namespace Surveys.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int? ScaleId { get; set; }
        public string Text { get; set; }
        public int CategoryId { get; set; }
        public int DisplayOrder {  get; set; }
        public Survey Survey { get; set; }
        public Category Category { get; set; }
        public RatingScale? RatingScale { get; set; }
        public ICollection<Answer>? Answers { get; set; }


    }
}
