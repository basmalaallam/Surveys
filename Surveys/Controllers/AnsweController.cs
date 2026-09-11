using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public AnswerController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAnswers")]
        public async Task<ActionResult> GetAnswers()
        {
            var answerList = await _context.Answers.ToListAsync();
            return Ok(answerList);
        }

        [HttpGet("GetAnswer/{id}")]
        public async Task<ActionResult> GetAnswer(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer == null) return NotFound();

            return Ok(answer);
        }

        [HttpPost("SubmitAnswer")]
        public async Task<ActionResult> SubmitAnswer(AnswerDTO dto)
        {
            var response = await _context.SurveyResponses.FindAsync(dto.SurveyResponseId);
            if (response == null) return NotFound("Survey response not found.");

            if (response.SubmittedAt != null)
            {
                return BadRequest("This survey has already been submitted — answers can no longer be changed.");
            }

            var survey = await _context.Surveys.FindAsync(response.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (DateTime.UtcNow > survey.EndDate)
            {
                return BadRequest("This survey's deadline has passed. Your answer was not saved.");
            }

            var question = await _context.Questions.FindAsync(dto.QuestionId);
            if (question == null) return NotFound("Question not found.");

            if (question.SurveyId != response.SurveyId)
            {
                return BadRequest("This question does not belong to the survey being answered.");
            }


            bool isTextQuestion = question.ScaleId == null;

            if (isTextQuestion && string.IsNullOrWhiteSpace(dto.AnswerText))
                return BadRequest("This question is open-text and requires AnswerText.");

            if (!isTextQuestion && !dto.SelectedOptionId.HasValue)
                return BadRequest("This question is rating-based and requires SelectedOptionId.");

            // If the employee already answered this question (came back and changed their mind before submitting)
            // Update the existing row instead of creating a duplicate.
            var existing = await _context.Answers.FirstOrDefaultAsync(a =>
                a.SurveyResponseId == dto.SurveyResponseId && a.QuestionId == dto.QuestionId);

            if (existing != null)
            {
                existing.SelectedOptionId = dto.SelectedOptionId;
                existing.AnswerText = dto.AnswerText;
                await _context.SaveChangesAsync();
                return Ok(existing);
            }

            var answer = new Answer
            {
                SurveyResponseId = dto.SurveyResponseId,
                QuestionId = dto.QuestionId,
                SelectedOptionId = dto.SelectedOptionId,
                AnswerText = dto.AnswerText,
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            return Ok(answer);
        }
    }
}