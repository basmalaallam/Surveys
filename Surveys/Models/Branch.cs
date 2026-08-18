namespace Surveys.Models
{
    public class Branch
    {
        public Branch ()
        {
            Employees = [];
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public ICollection<Employee>? Employees { get; set; }

    }
}
