using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public SurveyController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetSurveys")]
        public async Task<ActionResult> GetSurveys()
        {
            var surveyList = await _context.Surveys.ToListAsync();
            return Ok(surveyList);
        }

        [HttpGet("GetSurveyById/{id}")]
        public async Task<ActionResult> GetSurveyById(int id)
        {
            var survey = await _context.Surveys.FindAsync(id);
            if (survey == null) return NotFound();

            return Ok(survey);
        }

        [HttpPost("AddSurveys")]
        public async Task<ActionResult> AddSurveys(SurveyDTO s)
        {
            var survey = new Survey
            {
                Title = s.Title,
                Description = s.Description,
                CreatedBy = s.CreatedBy,
                CategoryId = s.CategoryId,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Status = "draft",
                CreatedAt = DateTime.UtcNow,
                LastUpdatedAt = DateTime.UtcNow,
            };

            _context.Surveys.Add(survey);
            await _context.SaveChangesAsync();

            return Ok(survey);
        }

        [HttpPut("UpdateSurvey/{id}")]
        public async Task<ActionResult> UpdateSurvey(SurveyDTO s, int id)
        {
            var survey = await _context.Surveys.FindAsync(id);
            if (survey == null) return NotFound();

            survey.Title = s.Title;
            survey.Description = s.Description;
            survey.CreatedBy = s.CreatedBy;
            survey.CategoryId = s.CategoryId;
            survey.StartDate = s.StartDate;
            survey.EndDate = s.EndDate;
            survey.LastUpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return Ok(survey);
        }

        [HttpPut("UpdateSurveyStatus/{id}")]
        public async Task<ActionResult> UpdateSurveyStatus(int id, UpdateSurveyStatusDTO dto)
        {
            var survey = await _context.Surveys.FindAsync(id);
            
            if (survey == null) return NotFound();

            var newStatus = dto.Status;

            if (survey.Status == newStatus)
            {
                return Ok(survey); 
            }

            if (survey.Status == "draft" && newStatus == "active")
            {
                // publishing the survey 

                var hasQuestions = await _context.Questions.AnyAsync(q => q.SurveyId == id);
                if (!hasQuestions)
                {
                    return BadRequest("Cannot publish a survey with no questions. Add at least one question first.");
                }
            }
            else if (survey.Status == "draft" && newStatus == "closed")
            {
                // cancelling before it ever went live 
            }
            else if (survey.Status == "active" && newStatus == "closed")
            {
                // closing a live survey 
            }
            else
            {
                return BadRequest($"Cannot change status from '{survey.Status}' to '{newStatus}'.");
            }

            survey.Status = newStatus;
            survey.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(survey);
        }

        [HttpDelete("DeleteSurvey/{id}")]
        public async Task<ActionResult> DeleteSurvey(int id)
        {
            var survey = await _context.Surveys.FindAsync(id);
            if (survey == null) return NotFound();

            if (survey.Status != "draft")
            {
                return BadRequest("Only draft surveys can be deleted. Close an active survey instead.");
            }

            _context.Surveys.Remove(survey);
            await _context.SaveChangesAsync();

            return Ok(survey);
        }
    }
}