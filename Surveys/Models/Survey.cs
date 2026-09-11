namespace Surveys.Models
{
    public class Survey
    {
        public Survey () 
        {
            Questions = [];
            SurveyResponses = [];
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public int CategoryId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public Employee Employee { get; set; }
        public Category Category { get; set; }
        public ICollection<Question> Questions { get; set; }
        public ICollection<SurveyResponse>? SurveyResponses { get; set; }

    }
}
