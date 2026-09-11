using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public RoleController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetRoles")]
        public async Task<ActionResult> GetRoles()
        {
            var roleList = await _context.Roles.ToListAsync();
            return Ok(roleList);
        }

        [HttpPost("AddRoles")]
        public async Task<ActionResult> AddRoles(RoleDTO r)
        {
            var role = new Role
            {
                Name = r.Name,
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return Ok(role);
        }

        [HttpPut("UpdateRole/{id}")]
        public async Task<ActionResult> UpdateRole(RoleDTO r, int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            role.Name = r.Name;

            await _context.SaveChangesAsync();
            return Ok(role);
        }

        [HttpDelete("DeleteRole/{id}")]
        public async Task<ActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            bool inUse = await _context.Employees.AnyAsync(e => e.RoleId == id);
            if (inUse)
            {
                return BadRequest("Cannot delete a role that is still assigned to employees.");
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return Ok(role);
        }
    }
}