using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "HRAdmin,BranchManager,SystemAdmin")] // reports are admin/manager-facing
    public class ReportController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public ReportController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("CompletionRate/{surveyId}")]
        public async Task<ActionResult> GetCompletionRate(int surveyId)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null) return NotFound("Survey not found.");

            var total = await _context.SurveyAssignments.CountAsync(a => a.SurveyId == surveyId);
            var completed = await _context.SurveyAssignments
                .CountAsync(a => a.SurveyId == surveyId && a.Status == "completed");
            var inProgress = await _context.SurveyAssignments
                .CountAsync(a => a.SurveyId == surveyId && a.Status == "in-progress");
            var expired = await _context.SurveyAssignments
                .CountAsync(a => a.SurveyId == surveyId && a.Status == "expired");

            return Ok(new
            {
                surveyId,
                surveyTitle = survey.Title,
                totalAssigned = total,
                completed,
                inProgress,
                pending = total - completed - inProgress - expired,
                expired,
                completionRatePercent = total == 0 ? 0 : Math.Round(completed * 100.0 / total, 1)
            });
        }

        [HttpGet("QuestionResults/{surveyId}")]
        public async Task<ActionResult> GetQuestionResults(int surveyId)
        {
            var questions = await _context.Questions
                .Where(q => q.SurveyId == surveyId)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();

            if (questions.Count == 0) return NotFound("No questions found for this survey.");

            var results = new List<object>();

            foreach (var question in questions)
            {
                if (question.ScaleId == null)
                {
                    // Open-text question — return the raw answers, no aggregation to compute.
                    var textAnswers = await _context.Answers
                        .Where(a => a.QuestionId == question.Id && a.AnswerText != null)
                        .Select(a => a.AnswerText)
                        .ToListAsync();

                    results.Add(new
                    {
                        questionId = question.Id,
                        question.Text,
                        type = "text",
                        responseCount = textAnswers.Count,
                        answers = textAnswers
                    });
                }
                else
                {
                    // Rating question — average + distribution across each option.
                    var answers = await _context.Answers
                        .Where(a => a.QuestionId == question.Id && a.SelectedOptionId != null)
                        .Include(a => a.RatingOption)
                        .ToListAsync();

                    var distribution = answers
                        .GroupBy(a => a.RatingOption!.Label)
                        .Select(g => new { label = g.Key, count = g.Count() })
                        .ToList();

                    results.Add(new
                    {
                        questionId = question.Id,
                        question.Text,
                        type = "rating",
                        responseCount = answers.Count,
                        averageValue = answers.Count == 0 ? (double?)null
                            : Math.Round(answers.Average(a => a.RatingOption!.Value), 2),
                        distribution
                    });
                }
            }

            return Ok(results);
        }

        [HttpGet("ScoreByBranch/{surveyId}")]
        public async Task<ActionResult> GetScoreByBranch(int surveyId, [FromQuery] double lowThreshold = 3.0)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null) return NotFound("Survey not found.");

            // Anonymity note: this only ever returns branch-level averages — no EmployeeId,
            // no per-person data — even though the join underneath touches Employee for BranchId.
            var branchScores = await _context.Answers
                .Where(a => a.SurveyResponse.SurveyId == surveyId && a.SelectedOptionId != null)
                .Select(a => new { a.SurveyResponse.Employee.BranchId, a.RatingOption.Value })
                .GroupBy(x => x.BranchId)
                .Select(g => new
                {
                    branchId = g.Key,
                    averageScore = Math.Round(g.Average(x => x.Value), 2),
                    responseCount = g.Count()
                })
                .ToListAsync();

            var branchNames = await _context.Branches.ToDictionaryAsync(b => b.Id, b => b.Name);

            var result = branchScores
                .Select(b => new
                {
                    b.branchId,
                    branchName = branchNames.GetValueOrDefault(b.branchId, "Unknown"),
                    b.averageScore,
                    b.responseCount,
                    flagged = b.averageScore < lowThreshold
                })
                .OrderByDescending(b => b.averageScore)
                .ToList();

            return Ok(result);
        }

        [HttpGet("ScoreByCategory/{surveyId}")]
        public async Task<ActionResult> GetScoreByCategory(int surveyId)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null) return NotFound("Survey not found.");

            var categoryScores = await _context.Answers
                .Where(a => a.SurveyResponse.SurveyId == surveyId && a.SelectedOptionId != null)
                .Select(a => new { a.Question.CategoryId, a.RatingOption.Value })
                .GroupBy(x => x.CategoryId)
                .Select(g => new
                {
                    categoryId = g.Key,
                    averageScore = Math.Round(g.Average(x => x.Value), 2),
                    responseCount = g.Count()
                })
                .ToListAsync();

            var categoryNames = await _context.Categories.ToDictionaryAsync(c => c.Id, c => c.Name);

            var result = categoryScores
                .Select(c => new
                {
                    c.categoryId,
                    categoryName = categoryNames.GetValueOrDefault(c.categoryId, "Unknown"),
                    c.averageScore,
                    c.responseCount
                })
                .OrderByDescending(c => c.averageScore)
                .ToList();

            return Ok(result);
        }
    }
}