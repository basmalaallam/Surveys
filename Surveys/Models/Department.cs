namespace Surveys.Models
{
    public class Department
    {
        public Department() 
        {
            Employees = [];
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Employee>? Employees { get; set; }

    }
}
