using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public BranchController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetBranches")]
        public async Task<ActionResult> GetBranches()
        {
            var branchList = await _context.Branches.ToListAsync();
            return Ok(branchList);
        }

        [HttpPost("AddBranches")]
        public async Task<ActionResult> AddBranches(BranchDTO b)
        {
            var branch = new Branch
            {
                Name = b.Name,
                Location = b.Location,
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            return Ok(branch);
        }

        [HttpPut("UpdateBranch/{id}")]
        public async Task<ActionResult> UpdateBranch(BranchDTO b, int id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null) return NotFound();

            branch.Name = b.Name;
            branch.Location = b.Location;

            await _context.SaveChangesAsync();
            return Ok(branch);
        }

        [HttpDelete("DeleteBranch/{id}")]
        public async Task<ActionResult> DeleteBranch(int id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null) return NotFound();

            bool hasEmployees = await _context.Employees.AnyAsync(e => e.BranchId == id);
            if (hasEmployees)
            {
                return BadRequest("Cannot delete a branch that still has employees assigned to it.");
            }

            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();

            return Ok(branch);
        }
    }
}