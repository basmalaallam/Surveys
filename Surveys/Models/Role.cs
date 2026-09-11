namespace Surveys.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } // Employee, HRAdmin, BranchManager, SystemAdmin
        public ICollection<Employee> Employees { get; set; }
    }
}