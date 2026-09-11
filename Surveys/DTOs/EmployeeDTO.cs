namespace Surveys.DTOs
{
    public class EmployeeDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public int RoleId { get; set; }
        public string Position { get; set; }
        public DateTime HireDate { get; set; }
    }
}
