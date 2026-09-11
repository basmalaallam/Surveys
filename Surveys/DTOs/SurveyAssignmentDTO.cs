namespace Surveys.DTOs
{
    public class SurveyAssignmentDTO
    {
        public int SurveyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime DueDate { get; set; }
    }
}
