namespace Surveys.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? Message { get; set; } 
        public string? Type { get; set; }  // "assignment", "reminder"
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }

        public Employee? Employee { get; set; }
    }
}