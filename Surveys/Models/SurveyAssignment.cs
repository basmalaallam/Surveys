namespace Surveys.Models
{
    public class SurveyAssignment
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AssignedDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "pending"; // pending, completed, expired

        public Survey? Survey { get; set; }
        public Employee? Employee { get; set; } 
    }
}