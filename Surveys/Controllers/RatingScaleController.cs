using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingScaleController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public RatingScaleController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetRatingScales")]
        public async Task<ActionResult> GetRatingScales()
        {
            var scales = await _context.RatingScales
                .Include(rs => rs.RatingOptions)
                .ToListAsync();

            return Ok(scales);
        }

        [HttpGet("GetRatingScale/{id}")]
        public async Task<ActionResult> GetRatingScale(int id)
        {
            var scale = await _context.RatingScales
                .Include(rs => rs.RatingOptions)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (scale == null) return NotFound();
            return Ok(scale);
        }

        [HttpPost("AddRatingScale")]
        public async Task<ActionResult> AddRatingScale(RatingScaleDTO dto)
        {
            var scale = new RatingScale
            {
                Name = dto.Name,
            };

            _context.RatingScales.Add(scale);
            await _context.SaveChangesAsync();

            return Ok(scale);
        }

        [HttpPut("UpdateRatingScale/{id}")]
        public async Task<ActionResult> UpdateRatingScale(RatingScaleDTO dto, int id)
        {
            var scale = await _context.RatingScales.FindAsync(id);
            if (scale == null) return NotFound();

            scale.Name = dto.Name;

            await _context.SaveChangesAsync();
            return Ok(scale);
        }

        [HttpDelete("DeleteRatingScale/{id}")]
        public async Task<ActionResult> DeleteRatingScale(int id)
        {
            var scale = await _context.RatingScales.FindAsync(id);
            if (scale == null) return NotFound();

            bool hasOptions = await _context.RatingOptions.AnyAsync(ro => ro.ScaleId == id);
            bool usedByQuestions = await _context.Questions.AnyAsync(q => q.ScaleId == id);

            if (hasOptions || usedByQuestions)
            {
                return BadRequest("Cannot delete a rating scale that still has options or is used by questions. Delete its options first.");
            }

            _context.RatingScales.Remove(scale);
            await _context.SaveChangesAsync();

            return Ok(scale);
        }
    }
}