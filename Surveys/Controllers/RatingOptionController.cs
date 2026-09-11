using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingOptionController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public RatingOptionController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetRatingOptions")]
        public async Task<ActionResult> GetRatingOptions()
        {
            var options = await _context.RatingOptions.ToListAsync();
            return Ok(options);
        }

        [HttpGet("GetRatingOptionsByScale/{scaleId}")]
        public async Task<ActionResult> GetRatingOptionsByScale(int scaleId)
        {
            var options = await _context.RatingOptions
                .Where(ro => ro.ScaleId == scaleId)
                .OrderBy(ro => ro.DisplayOrder)
                .ToListAsync();

            return Ok(options);
        }

        [HttpPost("AddRatingOption")]
        public async Task<ActionResult> AddRatingOption(RatingOptionDTO dto)
        {
            var scaleExists = await _context.RatingScales.AnyAsync(rs => rs.Id == dto.ScaleId);
            if (!scaleExists) return NotFound("Rating scale not found.");

            var option = new RatingOption
            {
                ScaleId = dto.ScaleId,
                Label = dto.Label,
                Value = dto.Value,
                DisplayOrder = dto.DisplayOrder,
            };

            _context.RatingOptions.Add(option);
            await _context.SaveChangesAsync();

            return Ok(option);
        }

        [HttpPut("UpdateRatingOption/{id}")]
        public async Task<ActionResult> UpdateRatingOption(RatingOptionDTO dto, int id)
        {
            var option = await _context.RatingOptions.FindAsync(id);
            if (option == null) return NotFound();

            option.Label = dto.Label;
            option.Value = dto.Value;
            option.DisplayOrder = dto.DisplayOrder;
            // ScaleId intentionally not editable — moving an option to a different
            // scale doesn't make sense; delete and recreate under the new scale instead.

            await _context.SaveChangesAsync();
            return Ok(option);
        }

        [HttpDelete("DeleteRatingOption/{id}")]
        public async Task<ActionResult> DeleteRatingOption(int id)
        {
            var option = await _context.RatingOptions.FindAsync(id);
            if (option == null) return NotFound();

            bool inUse = await _context.Answers.AnyAsync(a => a.SelectedOptionId == id);
            if (inUse)
            {
                return BadRequest("Cannot delete a rating option that has already been used in submitted answers.");
            }

            _context.RatingOptions.Remove(option);
            await _context.SaveChangesAsync();

            return Ok(option);
        }
    }
}