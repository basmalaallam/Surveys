using System.ComponentModel.DataAnnotations;

namespace Surveys.DTOs
{
    public class SurveyDTO : IValidatableObject   // ← the fix: implement the interface
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public int CategoryId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "EndDate must be after StartDate",
                    new[] { nameof(EndDate) });
            }
        }
    }
}