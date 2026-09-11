using System.ComponentModel.DataAnnotations;

namespace Surveys.DTOs
{
    public class NotificationDTO
    {
        public int EmployeeId { get; set; }
        public string Message { get; set; } 

        [RegularExpression("^(assignment|reminder)$", ErrorMessage = "Type must be assignment or reminder")]
        public string Type { get; set; } 
    }
}