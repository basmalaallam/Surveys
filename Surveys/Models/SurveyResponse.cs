namespace Surveys.Models
{
    public class SurveyResponse
    {
        public SurveyResponse()
        {
            Answers = [];
        }
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? SubmittedAt { get; set; } // null until they actually finish
        public Employee Employee { get; set; }
        public Survey Survey { get; set; }
        public ICollection<Answer>? Answers { get; set; }
    }
}