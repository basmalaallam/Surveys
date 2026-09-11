using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public DepartmentController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetDepartments")]
        public async Task<ActionResult> GetDepartments()
        {
            var departmentsList = await _context.Departments.ToListAsync();
            return Ok(departmentsList);
        }

        [HttpPost("AddDepartments")]
        public async Task<ActionResult> AddDepartments(DepartmentDTO d)
        {
            var department = new Department
            {
                Name = d.Name,
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return Ok(department);
        }

        [HttpPut("UpdateDepartment/{id}")]
        public async Task<ActionResult> UpdateDepartment(DepartmentDTO d, int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            department.Name = d.Name;

            await _context.SaveChangesAsync();
            return Ok(department);
        }

        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            bool hasEmployees = await _context.Employees.AnyAsync(e => e.DepartmentId == id);
            if (hasEmployees)
            {
                return BadRequest("Cannot delete a department that still has employees assigned to it.");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return Ok(department);
        }
    }
}