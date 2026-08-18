using System.ComponentModel.DataAnnotations;

namespace Surveys.Models
{
    public class Category
    {
        public Category()
        {
            Questions = [];
            Surveys = [];
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Survey>? Surveys { get; set; }
        public ICollection<Question>? Questions { get; set; }
    }
}