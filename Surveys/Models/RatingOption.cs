namespace Surveys.Models
{
    public class RatingOption
    {
        public int Id { get; set; }
        public int ScaleId { get; set; }
        public string Label { get; set; }
        public int Value { get; set; }
        public int DisplayOrder { get; set; }
        public RatingScale RatingScale { get; set; }
        public ICollection<Answer>? Answers { get; set; }

    }
}
