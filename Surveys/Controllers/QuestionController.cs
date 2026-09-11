using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public QuestionController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetQuestions")]
        public async Task<ActionResult> GetQuestions()
        {
            var questions = await _context.Questions.ToListAsync();
            return Ok(questions);
        }

        [HttpGet("GetQuestionsBySurvey/{surveyId}")]
        public async Task<ActionResult> GetQuestionsBySurvey(int surveyId)
        {
            var questions = await _context.Questions
                .Where(q => q.SurveyId == surveyId)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();

            return Ok(questions);
        }

        [HttpPost("AddQuestion")]
        public async Task<ActionResult> AddQuestion(QuestionDTO dto)
        {
            var survey = await _context.Surveys.FindAsync(dto.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (survey.Status != "draft")
            {
                return BadRequest("Questions can only be added while the survey is still a draft.");
            }

            if (dto.ScaleId.HasValue)
            {
                bool scaleExists = await _context.RatingScales.AnyAsync(rs => rs.Id == dto.ScaleId);
                if (!scaleExists) return NotFound("Rating scale not found.");
            }

            var question = new Question
            {
                SurveyId = dto.SurveyId,
                ScaleId = dto.ScaleId,
                Text = dto.Text,
                CategoryId = dto.CategoryId,
                DisplayOrder = dto.DisplayOrder,
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return Ok(question);
        }

        [HttpPut("UpdateQuestion/{id}")]
        public async Task<ActionResult> UpdateQuestion(QuestionDTO dto, int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            var survey = await _context.Surveys.FindAsync(question.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            // FR2.5 — questions can't be edited once the survey has gone live,
            // since changing wording mid-survey would invalidate comparisons
            // between employees who already answered and those who haven't.
            if (survey.Status != "draft")
            {
                return BadRequest("Questions can only be edited while the survey is still a draft.");
            }

            question.Text = dto.Text;
            question.ScaleId = dto.ScaleId;
            question.CategoryId = dto.CategoryId;
            question.DisplayOrder = dto.DisplayOrder;
            // SurveyId intentionally not editable — a question shouldn't move
            // between surveys, only be edited within its own survey.

            await _context.SaveChangesAsync();
            return Ok(question);
        }

        [HttpDelete("DeleteQuestion/{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            var survey = await _context.Surveys.FindAsync(question.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (survey.Status != "draft")
            {
                return BadRequest("Questions can only be deleted while the survey is still a draft.");
            }

            bool hasAnswers = await _context.Answers.AnyAsync(a => a.QuestionId == id);
            if (hasAnswers)
            {
                return BadRequest("Cannot delete a question that already has answers.");
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return Ok(question);
        }
    }
}