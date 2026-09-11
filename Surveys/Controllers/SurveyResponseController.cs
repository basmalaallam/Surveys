using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;
using System.Reflection.Metadata;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyResponseController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public SurveyResponseController (SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetSurveyResponses")]

        public async Task<ActionResult> GetSurveyResponses()
        {
            var surveyResponseList = await _context.SurveyResponses.ToListAsync();
            return Ok(surveyResponseList);
        }
    }
}
