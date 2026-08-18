namespace Surveys.Models
{
    public class RatingScale
    {
        public RatingScale()
        {
            RatingOptions = [];
            Questions = [];
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<RatingOption>? RatingOptions { get; set; }
        public ICollection<Question>? Questions { get; set; }
    }
}