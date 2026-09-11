using System.ComponentModel.DataAnnotations;

namespace Surveys.DTOs
{
    public class UpdateSurveyStatusDTO
    {
        [RegularExpression("^(draft|active|closed)$", ErrorMessage = "Status must be draft, active, or closed")]
        public string Status { get; set; }
    }
}
