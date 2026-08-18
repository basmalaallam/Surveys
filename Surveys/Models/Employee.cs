namespace Surveys.Models
{
    public class Employee
    {
        public Employee () 
        {
            SurveyResponses = [];
            Surveys = [];
        }
        public int Id {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public string Position { get; set; }    
        public DateTime HireDate { get; set; }
        public bool IsDeleted { get; set; }
        public Branch Branch { get; set; }
        public Department Department { get; set; }
        public ICollection<SurveyResponse>? SurveyResponses { get; set; }
        public ICollection<Survey>? Surveys { get; set; }


    }
}
