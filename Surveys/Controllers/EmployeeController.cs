using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public EmployeeController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetEmployees")]
        public async Task<ActionResult> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();
            return Ok(employees);
        }

        [HttpGet("GetEmployee/{id}")]
        public async Task<ActionResult> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            return Ok(employee);
        }

        [HttpPost("AddEmployee")]
        public async Task<ActionResult> AddEmployee(EmployeeDTO dto)
        {
            bool emailTaken = await _context.Employees.AnyAsync(e => e.Email == dto.Email);
            if (emailTaken)
            {
                return BadRequest("An employee with this email already exists.");
            }

            var branchExists = await _context.Branches.AnyAsync(b => b.Id == dto.BranchId);
            if (!branchExists) return NotFound("Branch not found.");

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists) return NotFound("Department not found.");

            var roleExists = await _context.Roles.AnyAsync(r => r.Id == dto.RoleId);
            if (!roleExists) return NotFound("Role not found.");

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                BranchId = dto.BranchId,
                DepartmentId = dto.DepartmentId,
                RoleId = dto.RoleId,
                Position = dto.Position,
                HireDate = dto.HireDate,
                IsDeleted = false,
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return Ok(employee);
        }

        [HttpPut("UpdateEmployee/{id}")]
        public async Task<ActionResult> UpdateEmployee(EmployeeDTO dto, int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            bool emailTaken = await _context.Employees
                .AnyAsync(e => e.Email == dto.Email && e.Id != id);
            if (emailTaken)
            {
                return BadRequest("Another employee already uses this email.");
            }

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.BranchId = dto.BranchId;
            employee.DepartmentId = dto.DepartmentId;
            employee.RoleId = dto.RoleId;
            employee.Position = dto.Position;
            employee.HireDate = dto.HireDate;

            await _context.SaveChangesAsync();
            return Ok(employee);
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            // Soft delete only — never hard-delete an employee. Their historical
            // survey responses, answers, and audit trail must remain intact.
            employee.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok(employee);
        }
    }
}